using UnityEngine;

public class Quest : MonoBehaviour
{
    public string _name;
    public bool _isMainQuest;
    public int _questID;
    public int _toComplete;
    public bool _complete;

    public Quest(bool isMainQuest, string name, int toComplete, int questID)
    {
        _isMainQuest = isMainQuest;
        _name = name;
        _toComplete = toComplete;
        _questID = questID;
    }


}
