import api from "../server/api"

const calculate = async (data, setResults, setShowerror) => {


    try {

        const response = await api.post('/Commision', data)

        if (response.status === 200) {
            console.log(response.data)
            setResults(response.data)
        }

    } catch (error) {
    
        if(error.message.includes('400'))
            setShowerror(true)
        console.log(error)
    }

}

export default calculate
