using NUnit.Framework;
using UnityEngine;
using YesChef.Stations;
using YesChef.Tests;


public class KitchenSelectionTests : KitchenSceneTestBase
{
    [Test]
    public void EveryStationWorksFromTheFront()
    {
        int dead = 0, wrong =0;
        var stations = Object.FindObjectsByType<BaseStation>(FindObjectsSortMode.None);
        foreach (var station in stations)
        for(int turn = -45 ; turn <= 45 ; turn += 45)
            {
                var front = station.transform.forward;
                var face =Quaternion.Euler(0,turn,0) * -front;
                var picked =Chef.SelectFrom(station.transform.position + front ,face);

                if(picked == null) dead++;
                else if(picked != station) wrong++;
            }
            Debug.Log($"{dead} dead, {wrong} wrong ");
            Assert.AreEqual(0 ,dead +wrong);
    }
}