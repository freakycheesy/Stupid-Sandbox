using System.Collections.Generic;
using UnityEngine;

public class NetManager : MonoBehaviour
{
    public static NetManager instance;
    public Dictionary<int, NetPlayer> netPlayers = new();
}
