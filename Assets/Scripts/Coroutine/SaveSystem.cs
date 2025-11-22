using UnityEngine;
using System.Threading.Tasks;

public class SaveSystem : MonoBehaviour
{
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            SaveGame();
        }
    }

    public async void SaveGame()
    {
        Debug.Log("Game Saving Started");

        //Call the asynchronous save method and wait for its completion
        await SaveInSimulatedDisk();

        Debug.Log("Game Saved Successfully");
    }
    async Task SaveInSimulatedDisk()
    {
        //Simulate a delay of 3 seconds for saving process
        //We use Task.Delay to mimic an asynchronous save operation insted of WaitForSeconds
        await Task.Delay(3000); 
    }
}