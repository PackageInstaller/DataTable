using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml;
using UnityEngine;
using UnityEngine.Serialization;

public class LevelTriggerEventBase : MonoBehaviour
{
	[HideInInspector]
	public GameObject[] roleObjs = Array.Empty<GameObject>();

	[HideInInspector]
	public int numOfRole;

	[HideInInspector]
	public int numOfShowPoint;

	[HideInInspector]
	public int idInTeam;

	[HideInInspector]
	public int sortPriority;

	[HideInInspector]
	public bool delayEnabled;

	[HideInInspector]
	public int triggerTurn;

	[HideInInspector]
	public int triggerSide;

	[HideInInspector]
	public int triggerTime;

	[HideInInspector]
	public uint lookPoint;

	[HideInInspector]
	public float lookTime;

	[HideInInspector]
	public ABGBPOFKNJA mEventData = new ABGBPOFKNJA();

	protected FNPCDMBDLHL GJPJBIGBCKM;

	[HideInInspector]
	public int sideOp = 1;

	[HideInInspector]
	[FormerlySerializedAs("uniqueId")]
	public string UniqueId;

	protected const char OLDLBGGOILB = '|';

	protected const char AENJKPEOEJE = ',';

	protected XmlElement PLDPOFHAAMB;

	[CompilerGenerated]
	private int CAOBLFKIPJJ__BackingField;

	public int DJIINDFFMLF
	{
		get
		{
			return sideOp switch
			{
				0 => 0, 
				1 => 1, 
				2 => 2, 
				3 => 4, 
				4 => 8, 
				_ => 1, 
			};
		}
		set
		{
			switch ((StageSide)value)
			{
			case StageSide.Player1:
				sideOp = 1;
				break;
			case StageSide.Player2:
				sideOp = 2;
				break;
			case StageSide.Player3:
				sideOp = 3;
				break;
			case StageSide.Player4:
				sideOp = 4;
				break;
			default:
				sideOp = 0;
				break;
			}
		}
	}

	public int NGLEMGIDJMF
	{
		[CompilerGenerated]
		get
		{
			return CAOBLFKIPJJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CAOBLFKIPJJ__BackingField = value;
		}
	}

	public virtual void MBAAKFBMNON()
	{
	}

	public virtual void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		if (JJFCCPGGFEN.HasAttribute("unique_id"))
		{
			UniqueId = JJFCCPGGFEN.GetAttribute("unique_id");
		}
		else
		{
			UniqueId = Guid.NewGuid().ToString("N");
		}
		if (!JJFCCPGGFEN.HasAttribute("sort") || !JJFCCPGGFEN.HasAttribute("event_side"))
		{
			return;
		}
		sortPriority = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "sort");
		DJIINDFFMLF = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "event_side");
		if (JJFCCPGGFEN.HasAttribute("delay_enabled"))
		{
			delayEnabled = BKMHGHJGIKD.FHFMMCHILHP(JJFCCPGGFEN, "delay_enabled");
		}
		else
		{
			delayEnabled = false;
		}
		if (delayEnabled)
		{
			if (JJFCCPGGFEN.HasAttribute("delay_turn"))
			{
				triggerTurn = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "delay_turn");
			}
			if (JJFCCPGGFEN.HasAttribute("delay_side"))
			{
				triggerSide = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "delay_side");
			}
			if (JJFCCPGGFEN.HasAttribute("delay_time"))
			{
				triggerTime = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "delay_time");
			}
		}
		if (JJFCCPGGFEN.HasAttribute("look_point"))
		{
			lookPoint = BKMHGHJGIKD.ANLAFJGPLMP(JJFCCPGGFEN, "look_point");
		}
		if (JJFCCPGGFEN.HasAttribute("look_time"))
		{
			lookTime = BKMHGHJGIKD.EJGKDHBPJHO(JJFCCPGGFEN, "look_time");
		}
	}

	public virtual void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		ELBNPJGENDB(0, DMLAAAJAFLL);
	}

	private string NGIIINJNJAD()
	{
		//IL_0003: Invalid comparison between Unknown and I
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if ((nint)/*Error near IL_0005: Stack underflow*/ >= (nint)((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0012: Stack underflow*/ < 8)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0013: Stack underflow*/% /*Error near IL_0013: Stack underflow*/;
			/*Error near IL_0013: Unknown opcode: 0xE5*/;
		}
		_ = 4.49296148026343E-221;
		/*Error: End of method reached without returning.*/;
	}

	protected bool PCBMEIKEKJN(XmlElement JJFCCPGGFEN)
	{
		if (string.IsNullOrEmpty(UniqueId))
		{
			UniqueId = Guid.NewGuid().ToString("N");
		}
		JJFCCPGGFEN.SetAttribute("unique_id", UniqueId);
		JJFCCPGGFEN.SetAttribute("event_name", NGIIINJNJAD());
		JJFCCPGGFEN.SetAttribute("sort", sortPriority.ToString());
		JJFCCPGGFEN.SetAttribute("event_side", DJIINDFFMLF.ToString());
		JJFCCPGGFEN.SetAttribute("delay_enabled", delayEnabled.ToString());
		if (delayEnabled)
		{
			JJFCCPGGFEN.SetAttribute("delay_turn", triggerTurn.ToString());
			JJFCCPGGFEN.SetAttribute("delay_side", triggerSide.ToString());
			JJFCCPGGFEN.SetAttribute("delay_time", triggerTime.ToString());
		}
		JJFCCPGGFEN.SetAttribute("look_point", lookPoint.ToString());
		JJFCCPGGFEN.SetAttribute("look_time", lookTime.ToString());
		return LGDINJHBNNH(JJFCCPGGFEN);
	}

	protected virtual bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("args", "");
		return true;
	}

	public bool GCLANFKAMEE(uint EBIKBKEKOHI)
	{
		LevelTriggerEventBase[] array = UnityEngine.Object.FindObjectsOfType<LevelTriggerEventBase>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].NGLEMGIDJMF == EBIKBKEKOHI)
			{
				return true;
			}
		}
		return false;
	}

	protected void PNHMAIMCHNL(XmlElement JJFCCPGGFEN)
	{
		if (JJFCCPGGFEN.HasAttribute("event_name") && !JJFCCPGGFEN.GetAttribute("event_name").Equals(string.Empty))
		{
			gameObject.name = JJFCCPGGFEN.GetAttribute("event_name");
		}
		else
		{
			gameObject.name = ABFPJKGFBAP.PKHEOADBGLH.get_Item(mEventData.GJPJBIGBCKM).Item2;
		}
		int nOBENDIIKFJ = LLDKCAAJPLP.NOBENDIIKFJ;
		gameObject.name = nOBENDIIKFJ + "#" + gameObject.name;
		NGLEMGIDJMF = nOBENDIIKFJ;
		LLDKCAAJPLP.NOBENDIIKFJ++;
	}

	protected List<int> NABCKELIEKA()
	{
		EnemyGroup[] componentsInChildren = GameObject.Find("EnemyRoot").transform.GetComponentsInChildren<EnemyGroup>();
		List<int> list = new List<int>();
		EnemyGroup[] array = componentsInChildren;
		foreach (EnemyGroup enemyGroup in array)
		{
			if (enemyGroup != null)
			{
				list.Add(enemyGroup.GroupID);
			}
		}
		return list;
	}

	protected List<int> PDDEOKECIMH()
	{
		List<int> list = new List<int>();
		GameObject[] array = roleObjs;
		foreach (GameObject gameObject in array)
		{
			if (!(gameObject == null))
			{
				EnemyGroup component = gameObject.GetComponent<EnemyGroup>();
				if (component != null)
				{
					list.Add(component.GroupID);
				}
			}
		}
		return list;
	}

	public virtual bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		return true;
	}

	public bool FOOGKEPJKEG(uint NBLKKEKGAGC)
	{
		LevelTriggerBase[] array = UnityEngine.Object.FindObjectsOfType<LevelTriggerBase>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].NKADKGAMLLJ == NBLKKEKGAGC)
			{
				return true;
			}
		}
		return false;
	}

	protected Vector2[] EOOFPGNPJEF(string LOFOELMBDBM = "区域")
	{
		Transform transform = base.transform.Find(LOFOELMBDBM);
		if (transform != null)
		{
			Vector2 vector = new Vector2(transform.position.x, transform.position.z);
			BoxCollider component = transform.GetComponent<BoxCollider>();
			Vector2[] array = new Vector2[4];
			float y = transform.rotation.eulerAngles.y;
			if (component != null)
			{
				array[0] = vector + BKMHGHJGIKD.DCLAJKEOCMC(new Vector2(-1f * component.size.x / 2f, -1f * component.size.z / 2f), y);
				array[1] = vector + BKMHGHJGIKD.DCLAJKEOCMC(new Vector2(-1f * component.size.x / 2f, component.size.z / 2f), y);
				array[2] = vector + BKMHGHJGIKD.DCLAJKEOCMC(new Vector2(component.size.x / 2f, component.size.z / 2f), y);
				array[3] = vector + BKMHGHJGIKD.DCLAJKEOCMC(new Vector2(component.size.x / 2f, -1f * component.size.z / 2f), y);
			}
			List<Vector2> list = new List<Vector2>();
			Vector2[] array2 = array;
			foreach (Vector2 item in array2)
			{
				list.Add(item);
			}
			return list.ToArray();
		}
		return null;
	}
}
