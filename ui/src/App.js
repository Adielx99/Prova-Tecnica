import { useState } from 'react'
import './App.css'
import calculate from './functions/calculate'
import { useEffect } from 'react'

const App = () => {

  const [data, setData] = useState({ localSalesCount: 0, foreignSalesCount: 0, averageSaleAmount: 0 })

  const [results, setResults] = useState({ competitorCommissionAmount: 0, fCamaraCommissionAmount: 0 })

  const [showError, setShowerror] = useState(false)

  const handleChange = e => setData(prev => ({ ...prev, [e.target.name]: e.target.value }))

  const handleSubmit = async e => {

    e.preventDefault()

    await calculate(data, setResults, setShowerror)

  }

  useEffect(() => {
    setTimeout(() => {
      setShowerror(false)
    }, 5000)
  }, [showError])

  return (
    <div className="d-flex flex-column justify-content-center align-items-center vh-100">
      <div className="w-25 mx-auto position-relative">
        {
          showError && (
            <div className='alert w-100 alert-danger position-absolute top-100 start-50 translate-middle'>
              <small>Verify if the data is greater or equal than zero, except the last that must be higher than than zero</small>
            </div>
          )
        }
        <form className='p-2 border rounded-3 shadow bg-light-subtle' onSubmit={handleSubmit}>
          <h1 className='display-4 fw-bold fs-4'>Commission Calculator-Master</h1>

          <label className='mt-3'>Local Sales Count</label>
          <input type="number" className='form-control' name="localSalesCount" value={data.localSalesCount} onChange={handleChange} />

          <label>Foreign Sales Count</label>
          <input type="number" className='form-control' name="foreignSalesCount" value={data.foreignSalesCount} onChange={handleChange} />

          <label>Average Sale Amount</label>
          <input type="number" step="0.01" className='form-control' name="averageSaleAmount" value={data.averageSaleAmount} onChange={handleChange} />

          <button className='btn btn-primary rounded-pill w-100 mt-2 mb-3' type="submit">Calculate</button>
        </form>

        <div className="w-100 rounded-3 mt-3 shadow bg-light-subtle p-2 mx-auto">
          <h3>Results</h3>
          <p>Total FCamara commission: {results.fCamaraCommissionAmount}</p>
          <p>Total Competitor commission: {results.competitorCommissionAmount}</p>
        </div>

      </div>


    </div>
  )
}

export default App
