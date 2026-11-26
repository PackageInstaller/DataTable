using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;

public class TimelineLightGroupBridge : MonoBehaviour
{
	[Header("Control Group Id 映射")]
	[Range(1f, 15f)]
	[SerializeField]
	private int group1Id = 1;

	[Range(1f, 15f)]
	[SerializeField]
	private int group2Id = 2;

	[Range(1f, 15f)]
	[SerializeField]
	private int group3Id = 3;

	[Range(1f, 15f)]
	[SerializeField]
	private int group4Id = 4;

	[Range(1f, 15f)]
	[SerializeField]
	private int group5Id = 5;

	[Range(1f, 15f)]
	[SerializeField]
	private int group6Id = 6;

	[Range(1f, 15f)]
	[SerializeField]
	private int group7Id = 7;

	[Range(1f, 15f)]
	[SerializeField]
	private int group8Id = 8;

	[Range(1f, 15f)]
	[SerializeField]
	private int group9Id = 9;

	[Range(1f, 15f)]
	[SerializeField]
	private int group10Id = 10;

	[Range(1f, 15f)]
	[SerializeField]
	private int group11Id = 11;

	[Range(1f, 15f)]
	[SerializeField]
	private int group12Id = 12;

	[Range(1f, 15f)]
	[SerializeField]
	private int group13Id = 13;

	[Range(1f, 15f)]
	[SerializeField]
	private int group14Id = 14;

	[Range(1f, 15f)]
	[SerializeField]
	private int group15Id = 15;

	public void EnableGroup1()
	{
		SetMappedGroup(group1Id, "Group1", enabled: true);
	}

	public void EnableGroup2()
	{
		SetMappedGroup(group2Id, "Group2", enabled: true);
	}

	public void EnableGroup3()
	{
		SetMappedGroup(group3Id, "Group3", enabled: true);
	}

	public void EnableGroup4()
	{
		SetMappedGroup(group4Id, "Group4", enabled: true);
	}

	public void EnableGroup5()
	{
		SetMappedGroup(group5Id, "Group5", enabled: true);
	}

	public void EnableGroup6()
	{
		SetMappedGroup(group6Id, "Group6", enabled: true);
	}

	public void EnableGroup7()
	{
		SetMappedGroup(group7Id, "Group7", enabled: true);
	}

	public void EnableGroup8()
	{
		SetMappedGroup(group8Id, "Group8", enabled: true);
	}

	public void EnableGroup9()
	{
		SetMappedGroup(group9Id, "Group9", enabled: true);
	}

	public void EnableGroup10()
	{
		SetMappedGroup(group10Id, "Group10", enabled: true);
	}

	public void EnableGroup11()
	{
		SetMappedGroup(group11Id, "Group11", enabled: true);
	}

	public void EnableGroup12()
	{
		SetMappedGroup(group12Id, "Group12", enabled: true);
	}

	public void EnableGroup13()
	{
		SetMappedGroup(group13Id, "Group13", enabled: true);
	}

	public void EnableGroup14()
	{
		SetMappedGroup(group14Id, "Group14", enabled: true);
	}

	public void EnableGroup15()
	{
		SetMappedGroup(group15Id, "Group15", enabled: true);
	}

	public void DisableGroup1()
	{
		SetMappedGroup(group1Id, "Group1", enabled: false);
	}

	public void DisableGroup2()
	{
		SetMappedGroup(group2Id, "Group2", enabled: false);
	}

	public void DisableGroup3()
	{
		SetMappedGroup(group3Id, "Group3", enabled: false);
	}

	public void DisableGroup4()
	{
		SetMappedGroup(group4Id, "Group4", enabled: false);
	}

	public void DisableGroup5()
	{
		SetMappedGroup(group5Id, "Group5", enabled: false);
	}

	public void DisableGroup6()
	{
		SetMappedGroup(group6Id, "Group6", enabled: false);
	}

	public void DisableGroup7()
	{
		SetMappedGroup(group7Id, "Group7", enabled: false);
	}

	public void DisableGroup8()
	{
		SetMappedGroup(group8Id, "Group8", enabled: false);
	}

	public void DisableGroup9()
	{
		SetMappedGroup(group9Id, "Group9", enabled: false);
	}

	public void DisableGroup10()
	{
		SetMappedGroup(group10Id, "Group10", enabled: false);
	}

	public void DisableGroup11()
	{
		SetMappedGroup(group11Id, "Group11", enabled: false);
	}

	public void DisableGroup12()
	{
		SetMappedGroup(group12Id, "Group12", enabled: false);
	}

	public void DisableGroup13()
	{
		SetMappedGroup(group13Id, "Group13", enabled: false);
	}

	public void DisableGroup14()
	{
		SetMappedGroup(group14Id, "Group14", enabled: false);
	}

	public void DisableGroup15()
	{
		SetMappedGroup(group15Id, "Group15", enabled: false);
	}

	public void SetGroupEnabled(int controlGroupId, bool enabled)
	{
		if (IsValidGroupId(controlGroupId))
		{
			WorldSceneManager.SetLightContorlGroupEnabled(controlGroupId, enabled);
		}
	}

	public bool GetGroupEnabled(int controlGroupId)
	{
		if (!IsValidGroupId(controlGroupId))
		{
			return false;
		}
		return WorldSceneManager.GetLightContorlGroupEnabled(controlGroupId);
	}

	public void SetMappedGroupEnabled(int groupIndex, bool enabled)
	{
		int mappedControlGroupId = GetMappedControlGroupId(groupIndex);
		if (mappedControlGroupId > 0)
		{
			SetMappedGroup(mappedControlGroupId, $"Group{groupIndex}", enabled);
		}
	}

	public int GetMappedControlGroupId(int groupIndex)
	{
		return groupIndex switch
		{
			1 => group1Id, 
			2 => group2Id, 
			3 => group3Id, 
			4 => group4Id, 
			5 => group5Id, 
			6 => group6Id, 
			7 => group7Id, 
			8 => group8Id, 
			9 => group9Id, 
			10 => group10Id, 
			11 => group11Id, 
			12 => group12Id, 
			13 => group13Id, 
			14 => group14Id, 
			15 => group15Id, 
			_ => -1, 
		};
	}

	private void SetMappedGroup(int controlGroupId, string source, bool enabled)
	{
		if (IsValidGroupId(controlGroupId))
		{
			WorldSceneManager.SetLightContorlGroupEnabled(controlGroupId, enabled);
		}
	}

	private bool IsValidGroupId(int controlGroupId)
	{
		if (controlGroupId >= 1)
		{
			return controlGroupId <= 15;
		}
		return false;
	}
}
