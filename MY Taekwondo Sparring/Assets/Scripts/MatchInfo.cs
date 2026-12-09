using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatchInfo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //Set each round timer to 90 seconds
        //Set each rest timer to 60 seconds
    }

    // Update is called once per frame
    void Update()
    {
        //If winner of the match is the player, move on to next opponent
        //If winner of the match is bot, give player restart menu
        //If player wins against the final opponent, play tournament victory cutscene
    }
}

//Invoke = calling a function after a specific amount of time
//Coroutine = delaying things at specific points in a function
//Gameplay Loop = actions that the player must repeat to participate in the game
//Signposting = the use of words, imagery, visual and audio cues to help guide players through the game
