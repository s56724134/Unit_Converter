document.getElementById("converter-form").addEventListener("submit", async function(e)
{
    // 避免表單的預設行為
    e.preventDefault();

    const form = e.target;
    const formData = {
        Length: form.Length.value,
        From: form.From.value,
        To: form.To.value
    };

    try
    {
        
        const response = await fetch('/Length/ConvertLength', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(formData)
        });

        if (!response.ok) throw new Error("伺服器錯誤");

        const data = await response.json();
        // 將convert form隱藏起來然後把表單重置
        document.querySelector(".converter-form").style.display = "none";
        document.querySelector(".converter-form").reset();

        // 將result顯示出來
        document.querySelector(".result-container").style.display = "block";


        document.getElementById("result").innerText =`${data.length} ${data.from} = ${data.result} ${data.to}`;

    }

    catch(err)
    {
        alert("發生錯誤：" + err.message);
    } 
})

document.querySelector(".reset").addEventListener("click", function()
    {
        document.querySelector(".converter-form").style.display = "flex";

        document.querySelector(".result-container").style.display = "none";
    }
)