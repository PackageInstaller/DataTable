using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class SkillBase
{
	public int ID;

	public int vesrion;

	public WMInt Lv;

	public bool IsGrids;

	public bool IsNeedAction;

	public bool EnemyAttackBack;

	public string Name = string.Empty;

	public string Desc = string.Empty;

	public string DescWithoutBuff = string.Empty;

	public string DescWithLink = string.Empty;

	private string _cutinDialogue = string.Empty;

	private Dictionary<string, string> _cutinDialogueDic = new Dictionary<string, string>();

	public SkillCutinType SkillCutinType;

	public SkillShowType needCameraZoomIn;

	public bool CameraFocusOnCaster;

	public SkillType SkillType = SkillType.None;

	public SkillMode SkillMode;

	public List<SkillTag> SkillTagList;

	public string skillRangeStr;

	public string sIcon = string.Empty;

	public string SkillReadyState;

	public string SkillReadyStateParam;

	public string UseConditionLogic;

	public string SkillLogic;

	public List<SkillPerformData> PerformData;

	public List<SkillPerformData> PerformPhasesData;

	public Dictionary<string, object> DriverInfo;

	public List<StatusData> BuffData;

	public List<StatusData> StartBuffData;

	public string[] SkillParameter;

	public string[] SkillParameterValue;

	public int Duration;

	public int DamageCount = -1;

	public string SkillRangeDesc = string.Empty;

	public string SkillFieldDesc = string.Empty;

	public SkillRangeType SkillRangeType;

	public Dictionary<SkillTargets, string> SkillTargets;

	public bool IsNeedTarget;

	public bool CanChangeRange = true;

	public SkillCDType CDType;

	public int CDOnBattleStart;

	public int MaxCD = 1;

	public int MaxPower;

	public int UpperLimitPower;

	public int ChargePowerType;

	public MapGridType indicatorType;

	public string skillPerform;

	public string readyAction;

	public bool needClick;

	public int preWarningRound = -1;

	public bool alphaChange;

	public GridRangeType gridRangeType;

	public bool gridRangeIs99;

	public List<GridVector> rangeGrids = new List<GridVector>();

	public Dictionary<GridFilterType, List<string>> rangeGridsFilter = new Dictionary<GridFilterType, List<string>>();

	private WeaponShootWay shootWay = WeaponShootWay.Undefined;

	public bool isReckonInAction = true;

	public bool NeedGridBombPerform;

	public string warningGrid;

	public bool disableAfterMove;

	public bool NeedCutin
	{
		[CompilerGenerated]
		get
		{
			return SkillCutinType != SkillCutinType.None;
		}
	}

	public void SetShootWay(WeaponShootWay shootWay)
	{
		this.shootWay = shootWay;
	}

	public WeaponShootWay GetSkillWeaponShootWay(BaseUnitModel attacker)
	{
		return (shootWay != WeaponShootWay.Undefined) ? shootWay : attacker.MainWeaponShootWay;
	}

	public string GetCutinDialogue(int cardId)
	{
		string key = cardId.ToString();
		if (_cutinDialogueDic.ContainsKey(key))
		{
			return _cutinDialogueDic.get_Item(key);
		}
		return _cutinDialogue;
	}

	public void ParseCutinDialogue(string dialogue)
	{
		_cutinDialogue = dialogue;
		dialogue = dialogue.TrimEnd(';');
		if (!string.IsNullOrEmpty(dialogue) && dialogue.Contains(":"))
		{
			string[] array = dialogue.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(':');
				_cutinDialogueDic.Add(array2[0], array2[1]);
			}
		}
	}
}
