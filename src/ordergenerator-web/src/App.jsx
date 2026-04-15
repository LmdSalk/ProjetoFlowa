import { useState } from 'react'

function App() {
    const [symbol, setSymbol] = useState('PETR4')
    const [side, setSide] = useState('Compra')
    const [quantity, setQuantity] = useState('')
    const [price, setPrice] = useState('')
    const [result, setResult] = useState(null)
    const [error, setError] = useState('')
    const [loading, setLoading] = useState(false)

    async function handleSubmit(event) {
        event.preventDefault()

        setError('')
        setResult(null)
        setLoading(true)

        try {
            const response = await fetch('http://localhost:5002/api/orders', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify({
                    symbol,
                    side,
                    quantity: Number(quantity),
                    price: Number(price)
                })
            })

            const data = await response.json()

            if (!response.ok) {
                setError(data.message || 'Erro ao enviar ordem.')
                return
            }

            setResult(data)
        } catch {
            setError('Não foi possível conectar à API.')
        } finally {
            setLoading(false)
        }
    }

    return (
        <div className="container">
            <h1>OrderGenerator</h1>

            <form onSubmit={handleSubmit} className="form">
                <div className="field">
                    <label>Símbolo</label>
                    <select value={symbol} onChange={(e) => setSymbol(e.target.value)}>
                        <option value="PETR4">PETR4</option>
                        <option value="VALE3">VALE3</option>
                        <option value="VIIA4">VIIA4</option>
                    </select>
                </div>

                <div className="field">
                    <label>Lado</label>
                    <select value={side} onChange={(e) => setSide(e.target.value)}>
                        <option value="Compra">Compra</option>
                        <option value="Venda">Venda</option>
                    </select>
                </div>

                <div className="field">
                    <label>Quantidade</label>
                    <input
                        type="number"
                        min="1"
                        max="99999"
                        step="1"
                        value={quantity}
                        onChange={(e) => setQuantity(e.target.value)}
                        required
                    />
                </div>

                <div className="field">
                    <label>Preço</label>
                    <input
                        type="number"
                        min="0.01"
                        max="999.99"
                        step="0.01"
                        value={price}
                        onChange={(e) => setPrice(e.target.value)}
                        required
                    />
                </div>

                <button type="submit" disabled={loading}>
                    {loading ? 'Enviando...' : 'Enviar Ordem'}
                </button>
            </form>

            {error && (
                <div className="response error">
                    <h2>Erro</h2>
                    <p>{error}</p>
                </div>
            )}

            {result && (
                <div className="response success">
                    <h2>Resposta da requisição</h2>
                    <p><strong>Sucesso:</strong> {result.success ? 'Sim' : 'Não'}</p>
                    <p><strong>Mensagem:</strong> {result.message || '(vazia)'}</p>
                    <p><strong>ClOrdId:</strong> {result.clOrdId}</p>
                    <p><strong>Símbolo:</strong> {result.symbol}</p>
                    <p><strong>Lado:</strong> {result.side}</p>
                    <p><strong>Quantidade:</strong> {result.quantity}</p>
                    <p><strong>Preço:</strong> {result.price}</p>
                </div>
            )}
        </div>
    )
}

export default App