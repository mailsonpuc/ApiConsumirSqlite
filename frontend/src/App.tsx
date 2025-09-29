import { useState, type FormEvent } from 'react'
import styles from './Pessoa.module.css'

interface PessoaProps {
  cpf: string;
  cns: string;
  nome: string;
  nascimento: string;
  sexo: string;
  racaCor: string;
  falecido: string;
  dataFalecimento: string;
  mae: string;
  pai: string;
  celular: string;
  telefone: string;
  contato: string;
  email: string;
  rua: string;
  numero: string;
  complemento: string;
  bairro: string;
  cidade: string;
  estado: string;
  cep: string;
  rg: string;
  rgOrgaoEmissor: string;
  rgDataEmissao: string;
  nis: string;
}

function App() {
  const [cpf, setCpf] = useState("");
  const [pessoa, setPessoa] = useState<PessoaProps | null>(null);
  const [erro, setErro] = useState("");

  async function handleSearch(e: FormEvent) {
    e.preventDefault();

    // Verifica se o campo está vazio
    if (!cpf.trim()) {
      setErro("Por favor, digite um CPF.");
      setPessoa(null);
      return;
    }

    try {
      setErro("");
      const response = await fetch(`http://localhost:5109/api/Pessoas/${cpf}`, {
        headers: {
          Accept: 'text/plain'
        }
      });

      if (!response.ok) {
        throw new Error("CPF não encontrado.");
      }

      const data: PessoaProps = await response.json();
      setPessoa(data);
    } catch (error: any) {
      setErro(error.message || "Erro ao buscar CPF.");
      setPessoa(null);
    }
  }

  return (
    <div className={styles.container}>
      <form className={styles.form} onSubmit={handleSearch}>
        <input
          placeholder="Digite um CPF"
          value={cpf}
          onChange={(e) => setCpf(e.target.value)}
        />
        <button type="submit">Buscar</button>
      </form>

      {erro && <p className={styles.erro}>{erro}</p>}

      {pessoa && (
        <section className={styles.dados}>
          <h2>Dados da Pessoa</h2>
          <div className={styles.cpfBottom}>
            <strong>CPF:</strong> {pessoa.cpf}
          </div>

          <div className={styles.infoGrid}>
            <p><strong>Nome:</strong> {pessoa.nome}</p>
            <p><strong>CNS:</strong> {pessoa.cns}</p>
            <p><strong>Nascimento:</strong> {pessoa.nascimento}</p>
            <p><strong>Sexo:</strong> {pessoa.sexo}</p>
            <p><strong>Raça/Cor:</strong> {pessoa.racaCor}</p>
            <p><strong>Falecido:</strong> {pessoa.falecido === "1" ? "Sim" : "Não"}</p>
            <p><strong>Data Falecimento:</strong> {pessoa.dataFalecimento}</p>
            <p><strong>Mãe:</strong> {pessoa.mae}</p>
            <p><strong>Pai:</strong> {pessoa.pai}</p>
            <p><strong>Celular:</strong> {pessoa.celular}</p>
            <p><strong>Telefone:</strong> {pessoa.telefone}</p>
            <p><strong>Contato:</strong> {pessoa.contato}</p>
            <p><strong>Email:</strong> {pessoa.email}</p>
            <p><strong>Rua:</strong> {pessoa.rua}</p>
            <p><strong>Número:</strong> {pessoa.numero}</p>
            <p><strong>Complemento:</strong> {pessoa.complemento}</p>
            <p><strong>Bairro:</strong> {pessoa.bairro}</p>
            <p><strong>Cidade:</strong> {pessoa.cidade}</p>
            <p><strong>Estado:</strong> {pessoa.estado}</p>
            <p><strong>CEP:</strong> {pessoa.cep}</p>
            <p><strong>RG:</strong> {pessoa.rg}</p>
            <p><strong>Orgão Emissor:</strong> {pessoa.rgOrgaoEmissor}</p>
            <p><strong>Data de Emissão:</strong> {pessoa.rgDataEmissao}</p>
            <p><strong>NIS:</strong> {pessoa.nis}</p>
          </div>

        </section>
      )}
    </div>
  )
}

export default App
