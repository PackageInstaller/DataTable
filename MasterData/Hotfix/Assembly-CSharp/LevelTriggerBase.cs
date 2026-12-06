using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml;
using LogEngine;
using UnityEngine;

public class LevelTriggerBase : MonoBehaviour
{
	[SerializeField]
	public GameObject[] roleObjs = new GameObject[0];

	[SerializeField]
	public int numOfRole;

	[SerializeField]
	public bool bSetTriggerPhrase;

	[SerializeField]
	public int triggerTurn;

	[SerializeField]
	public int triggerPhrase;

	public bool[] sideOp = new bool[4];

	public uint IsOnceTurnTrigger;

	public uint IsIncompleteTrigger;

	public uint IsInitialTrigger;

	public bool FirstRoundCheck;

	private int GCEKBNJHIIM = 6;

	public bool[] triggerTimeToggleValue = new bool[6];

	[SerializeField]
	public int stepId;

	public BKMHGHJGIKD mTriggerData;

	public bool bRepeatLimit;

	public int maxTriggerCount = 1;

	public int delayInMillionSecond;

	[CompilerGenerated]
	private int NJCMEFMHFAA__BackingField;

	protected bool HAEDHDBFIFN;

	public int CJHPHIAGJOA
	{
		get
		{
			int num = 0;
			for (int i = 0; i < sideOp.Length; i++)
			{
				if (sideOp[i])
				{
					num += 1 << i;
				}
			}
			return num;
		}
		set
		{
			for (int i = 0; i < sideOp.Length; i++)
			{
				sideOp[i] = ((value >> i) & 1) == 1;
			}
		}
	}

	public int IKNMNCMPEJI
	{
		get
		{
			int num = 0;
			for (int i = 1; i < triggerTimeToggleValue.Length; i++)
			{
				if (triggerTimeToggleValue[i])
				{
					num |= 1 << i - 1;
				}
			}
			return num;
		}
		set
		{
			if (triggerTimeToggleValue.Length < GCEKBNJHIIM)
			{
				triggerTimeToggleValue = new bool[GCEKBNJHIIM];
			}
			if (value == 0)
			{
				triggerTimeToggleValue[0] = true;
			}
			for (int i = 1; i < triggerTimeToggleValue.Length; i++)
			{
				bool flag = (value & (1 << i - 1)) != 0;
				triggerTimeToggleValue[i] = flag;
			}
		}
	}

	public int NKADKGAMLLJ
	{
		[CompilerGenerated]
		get
		{
			return NJCMEFMHFAA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NJCMEFMHFAA__BackingField = value;
		}
	}

	private void IFEGPJOAAAD(XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("Roles");
		for (int i = 0; i < roleObjs.Length; i++)
		{
			if (!(roleObjs[i] == null))
			{
				if (roleObjs[i].GetComponent<EnemyGroup>() != null)
				{
					BNLLEMNFBGM(roleObjs[i], xmlElement, JLAKIDBEJPC);
				}
				else
				{
					OAJLFFGMKHN(roleObjs[i], xmlElement, 0, JLAKIDBEJPC);
				}
			}
		}
		JJFCCPGGFEN.AppendChild(xmlElement);
	}

	public unsafe Vector2[] EOOFPGNPJEF()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Invalid comparison between Unknown and I8
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and F4
		//IL_017f: Invalid comparison between Unknown and I4
		//IL_00d4: Invalid comparison between Unknown and I
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected Obj, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Invalid comparison between Unknown and I
		//IL_0147: Invalid comparison between Unknown and I
		//IL_014a: Invalid comparison between Unknown and I
		//IL_00c7: Invalid comparison between F8 and I4
		//IL_0126: Invalid comparison between Unknown and I
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Invalid comparison between Unknown and I
		//IL_0163: Invalid comparison between Unknown and F4
		//IL_00cc: Invalid comparison between Unknown and I4
		//IL_0159: Invalid comparison between Unknown and I4
		//IL_0163: Invalid comparison between Unknown and F4
		//IL_00fe: Invalid comparison between Unknown and I4
		//IL_017f: Invalid comparison between Unknown and I4
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Invalid comparison between Unknown and I8
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042->IL0042: Incompatible stack heights: 1 vs 0
		//IL_0146->IL00f8: Incompatible stack heights: 0 vs 1
		//IL_00ce->IL0126: Incompatible stack heights: 0 vs 1
		//IL_0142->IL0142: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if ((long)/*Error near IL_0005: Stack underflow*/ == checked((long)/*Error near IL_0003: Stack underflow*/))
			{
				if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_000c: Stack underflow*/* *(short*)(nint)/*Error near IL_000b: Stack underflow*/;
				/*Error near IL_000c: Unknown opcode: 0xF5*/;
			}
			if (/*Error near IL_003b: Stack underflow*/ >= /*Error near IL_003b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_003d: Stack underflow*/ >= /*Error near IL_003d: Stack underflow*/)
			{
				if ((int)/*Error near IL_0042: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				while (true)
				{
					if (!((float)/*Error near IL_0049: Stack underflow*/ < 4.0978847E-08f))
					{
						if ((int)/*Error near IL_004e: Stack underflow*/ != 0)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0053: Stack underflow*/ >= /*Error near IL_0053: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 2;
						/*Error near IL_0054: Not a type handle*/;
					}
					if (/*Error near IL_0084: Stack underflow*/ <= /*Error near IL_0084: Stack underflow*/)
					{
						break;
					}
					_ = (int)/*Error near IL_0085: Stack underflow*/;
					/*Error near IL_0085: starg 54 (out-of-bounds)*/;
					if (/*Error near IL_0089: Stack underflow*/ < /*Error near IL_0089: Stack underflow*/)
					{
						_ = 7;
						continue;
					}
					goto IL_0089;
				}
				_ = /*Error near IL_00f8: Stack underflow*/+ /*Error near IL_00f8: Stack underflow*/;
				goto IL_012e;
			}
			/*Error near IL_0057: Invalid branch target*/;
		}
		if (/*Error near IL_0022: Stack underflow*/ > /*Error near IL_0022: Stack underflow*/)
		{
			if ((int)/*Error near IL_0026: Stack underflow*/ >= (int)(*(ushort*)(nint)/*Error near IL_0023: Stack underflow*/))
			{
				if (/*Error near IL_0028: Stack underflow*/ >= /*Error near IL_0028: Stack underflow*/)
				{
					_ = /*Error near IL_0029: Stack underflow*/- /*Error near IL_0029: Stack underflow*/;
					/*Error near IL_0029: Unknown opcode: 0xFA*/;
				}
				/*Error near IL_0065: Invalid branch target*/;
			}
		}
		else if (/*Error near IL_005d: Stack underflow*/ < /*Error near IL_005d: Stack underflow*/)
		{
			if (/*Error near IL_009b: Stack underflow*/ <= /*Error near IL_009b: Stack underflow*/)
			{
				if ((int)(*(byte*)(int)(uint)/*Error near IL_009c: Stack underflow*/) == (nint)this)
				{
					/*Error near IL_00a0: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_00d6: Stack underflow*/ <= (nint)((Array)/*Error near IL_00d4: Stack underflow*/).LongLength)
				{
					if (/*Error near IL_00db: Stack underflow*/ == /*Error near IL_00db: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_00db: Unknown opcode: 0x77*/;
				}
				checked
				{
					if (/*Error near IL_010c: Stack underflow*/ >= /*Error near IL_010a: Stack underflow*/+ unchecked(/*Error near IL_0109: Stack underflow*/ - /*Error near IL_0109: Stack underflow*/))
					{
						goto IL_010c;
					}
					goto IL_0142;
				}
			}
			if ((long)/*Error near IL_0111: Stack underflow*/ >= (long)checked((ulong)/*Error near IL_010f: Stack underflow*/))
			{
				/*Error near IL_0111: Invalid branch target*/;
			}
			goto IL_0143;
		}
		/*Error near IL_005d: Unknown opcode: 0x24*/;
		IL_0089:
		if ((nint)/*Error near IL_008c: Stack underflow*/ <= checked((nint)/*Error near IL_008a: Stack underflow*/))
		{
			if ((nint)/*Error near IL_008f: Stack underflow*/ >= (nint)checked((nuint)/*Error near IL_008d: Stack underflow*/))
			{
				/*Error near IL_008f: Invalid branch target*/;
			}
			if (/*Error near IL_00c5: Stack underflow*/ <= /*Error near IL_00c5: Stack underflow*/)
			{
				if (!((double)/*Error near IL_00c6: Stack underflow*/ < 0.0))
				{
					if (/*Error near IL_00cb: Stack underflow*/ == /*Error near IL_00cb: Stack underflow*/)
					{
						if ((int)/*Error near IL_00ce: Stack underflow*/ > (int)/*Error near IL_00cc: Stack underflow*/)
						{
							goto IL_0126;
						}
						if (/*Error near IL_0106: Stack underflow*/ <= /*Error near IL_0106: Stack underflow*/)
						{
							/*Error near IL_017d: Metadata token must be either a methoddef, memberref or methodspec*/;
						}
						if (/*Error near IL_0109: Stack underflow*/ != /*Error near IL_0107: Stack underflow*/>> (int)/*Error near IL_0107: Stack underflow*/)
						{
							if ((long)/*Error near IL_0165: Stack underflow*/ > (long)checked((ulong)/*Error near IL_0163: Stack underflow*/))
							{
								goto IL_0165;
							}
							goto IL_0199;
						}
						if (/*Error near IL_010c: Stack underflow*/ >= checked(/*Error near IL_010a: Stack underflow*/ + /*Error near IL_010a: Stack underflow*/))
						{
							goto IL_010c;
						}
					}
					else
					{
						if (/*Error near IL_013f: Stack underflow*/ < /*Error near IL_013f: Stack underflow*/)
						{
							if (/*Error near IL_017a: Stack underflow*/ > /*Error near IL_017a: Stack underflow*/)
							{
								if ((int)/*Error near IL_0181: Stack underflow*/ < 539500350)
								{
									goto IL_0181;
								}
								goto IL_01a4;
							}
							/*Error near IL_01a0: Invalid calli metadata token*/;
						}
						if (/*Error near IL_0141: Stack underflow*/ > /*Error near IL_0141: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = (float)/*Error near IL_0142: Stack underflow*/;
					}
					goto IL_0142;
				}
				if (/*Error near IL_00fc: Stack underflow*/ <= /*Error near IL_00fc: Stack underflow*/)
				{
					goto IL_0136;
				}
				short num = *(short*)(nint)/*Error near IL_00fd: Stack underflow*/;
				if ((int)/*Error near IL_0100: Stack underflow*/ <= (int)checked((short)unchecked((uint)num)))
				{
					goto IL_0100;
				}
			}
			else if (/*Error near IL_0100: Stack underflow*/ <= /*Error near IL_0100: Stack underflow*/)
			{
				goto IL_0100;
			}
			checked
			{
				if (/*Error near IL_0136: Stack underflow*/ >= /*Error near IL_0134: Stack underflow*/+ unchecked(/*Error near IL_0133: Stack underflow*/ - /*Error near IL_0133: Stack underflow*/))
				{
					goto IL_0136;
				}
				goto IL_016c;
			}
		}
		if (/*Error near IL_00ed: Stack underflow*/ <= /*Error near IL_00ed: Stack underflow*/)
		{
			if ((int)/*Error near IL_00f2: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_00f4: Stack underflow*/ <= /*Error near IL_00f4: Stack underflow*/)
			{
				return (Vector2[])/*Error near IL_00f5: Stack underflow*/;
			}
			goto IL_012e;
		}
		nint num2;
		if (/*Error near IL_0125: Stack underflow*/ == /*Error near IL_0125: Stack underflow*/)
		{
			num2 = checked((nint)/*Error near IL_0126: Stack underflow*/);
			goto IL_0126;
		}
		goto IL_0143;
		IL_0143:
		if (/*Error near IL_0145: Stack underflow*/ > /*Error near IL_0145: Stack underflow*/)
		{
			/*Error near IL_0145: Unknown opcode: 0xB2*/;
		}
		if ((int)/*Error near IL_0181: Stack underflow*/ < 539500350)
		{
			goto IL_0181;
		}
		goto IL_01a4;
		IL_010c:
		if (/*Error near IL_0111: Stack underflow*/ <= /*Error near IL_0111: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0111: Invalid branch target*/;
		IL_012e:
		if (/*Error near IL_0133: Stack underflow*/ < /*Error near IL_0133: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0136: Stack underflow*/ >= checked(/*Error near IL_0134: Stack underflow*/ + /*Error near IL_0134: Stack underflow*/))
		{
			goto IL_0136;
		}
		goto IL_016c;
		IL_0136:
		if (/*Error near IL_013b: Stack underflow*/ <= /*Error near IL_013b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_013b: Invalid branch target*/;
		IL_0142:
		if (/*Error near IL_0146: Stack underflow*/ >= /*Error near IL_0142: ldloc 54 (out-of-bounds)*/)
		{
			goto IL_012e;
		}
		if ((nint)/*Error near IL_0149: Stack underflow*/ <= (nint)((Array)/*Error near IL_0147: Stack underflow*/).LongLength)
		{
			if ((nint)/*Error near IL_014c: Stack underflow*/ >= checked((nint)/*Error near IL_014a: Stack underflow*/))
			{
				if (/*Error near IL_014e: Stack underflow*/ < /*Error near IL_014e: Stack underflow*/)
				{
					/*Error near IL_019c: Unknown opcode: 0xBC*/;
				}
				if ((nint)/*Error near IL_0151: Stack underflow*/ > (nint)((Array)/*Error near IL_014f: Stack underflow*/).LongLength)
				{
					if (/*Error near IL_0156: Stack underflow*/ >= /*Error near IL_0156: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0158: Stack underflow*/ < /*Error near IL_0158: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_015e: Stack underflow*/ < (int)(uint)/*Error near IL_0159: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (!((float)/*Error near IL_0165: Stack underflow*/ <= -0.00056118064f))
					{
						goto IL_0165;
					}
					goto IL_0199;
				}
			}
			else
			{
				/*OpCode not supported: DebugBreak*/;
			}
			/*Error near IL_0184: Invalid branch target*/;
		}
		if (/*Error near IL_01a7: Stack underflow*/ <= /*Error near IL_01a7: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
		IL_01a4:
		/*Error near IL_01a4: Read out of bounds.*/;
		IL_0170:
		/*Error near IL_0170: Not a type handle*/;
		IL_016e:
		if (/*Error near IL_0170: Stack underflow*/ > /*Error near IL_0170: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_0170;
		IL_016c:
		if (/*Error near IL_016e: Stack underflow*/ == /*Error near IL_016e: Stack underflow*/)
		{
			goto IL_016e;
		}
		goto IL_01a4;
		IL_0126:
		if ((nint)/*Error near IL_0128: Stack underflow*/ > num2)
		{
			if (/*Error near IL_012d: Stack underflow*/ <= /*Error near IL_012d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_012f: Stack underflow*/ != /*Error near IL_012f: Stack underflow*/)
			{
				goto IL_016e;
			}
			if (/*Error near IL_0131: Stack underflow*/ != /*Error near IL_0131: Stack underflow*/)
			{
				if (/*Error near IL_0133: Stack underflow*/ == /*Error near IL_0133: Stack underflow*/)
				{
					if (/*Error near IL_0136: Stack underflow*/ >= checked(/*Error near IL_0134: Stack underflow*/ + /*Error near IL_0134: Stack underflow*/))
					{
						goto IL_0136;
					}
					goto IL_016c;
				}
				/*Error near IL_018c: Invalid branch target*/;
			}
			goto IL_0170;
		}
		if (!((float)/*Error near IL_0165: Stack underflow*/ <= -0.00056118064f))
		{
			goto IL_0165;
		}
		goto IL_0199;
		IL_0181:
		if ((int)/*Error near IL_0186: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0188: Stack underflow*/ < /*Error near IL_0188: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_018d: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_018e: Not a type handle*/;
		IL_0165:
		_ = 4;
		/*Error near IL_0166: Invalid metadata token*/;
		IL_0100:
		if (/*Error near IL_0105: Stack underflow*/ == /*Error near IL_0105: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0105: Unknown opcode: 0x77*/;
		IL_0199:
		if ((int)/*Error near IL_019e: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_019e: ldarg 2 (out-of-bounds)*/;
		/*Error near IL_019f: Unknown opcode: 0xE9*/;
	}

	private static void BNLLEMNFBGM(GameObject PFCCCLNHAFL, XmlElement LAOCNDJGLHF, XmlDocument JLAKIDBEJPC)
	{
		int key = (int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + PFCCCLNHAFL.GetComponent<EnemyGroup>().GroupID;
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("Group");
		xmlElement.SetAttribute("group_id", key.ToString());
		int num = 0;
		if (LLDKCAAJPLP.NHNBFBLHDDD.ContainsKey(key))
		{
			num = LLDKCAAJPLP.NHNBFBLHDDD.get_Item(key).get_Item(0);
		}
		else
		{
			num = LLDKCAAJPLP.DELGCJLMGAM();
			List<int> value = new List<int>();
			LLDKCAAJPLP.NHNBFBLHDDD.set_Item(key, value);
		}
		foreach (Transform item in PFCCCLNHAFL.transform)
		{
			if (item.GetComponent<EnemyGroup>() != null)
			{
				BNLLEMNFBGM(item.gameObject, xmlElement, JLAKIDBEJPC);
				continue;
			}
			OAJLFFGMKHN(item.gameObject, xmlElement, num, JLAKIDBEJPC);
			List<int> list = LLDKCAAJPLP.NHNBFBLHDDD.get_Item(key);
			if (!list.Contains(num))
			{
				list.Add(num);
			}
			num++;
		}
		LAOCNDJGLHF.AppendChild(xmlElement);
	}

	public virtual bool LGDINJHBNNH(XmlElement JJFCCPGGFEN, int IHCHOJFOAAJ = 0)
	{
		return true;
	}

	public virtual bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN, bool LIPMLLHIBKH = false)
	{
		JJFCCPGGFEN.SetAttribute("trigger_name", CBEFFMDPJDC());
		JJFCCPGGFEN.SetAttribute("delay", delayInMillionSecond.ToString());
		JJFCCPGGFEN.SetAttribute("repeat_limit", bRepeatLimit.ToString());
		JJFCCPGGFEN.SetAttribute("max_repeat", maxTriggerCount.ToString());
		JJFCCPGGFEN.SetAttribute("step_id", stepId.ToString());
		JJFCCPGGFEN.SetAttribute("phrase_open", bSetTriggerPhrase.ToString());
		JJFCCPGGFEN.SetAttribute("trigger_turn", triggerTurn.ToString());
		JJFCCPGGFEN.SetAttribute("trigger_phrase", triggerPhrase.ToString());
		JJFCCPGGFEN.SetAttribute("trigger_side", CJHPHIAGJOA.ToString());
		JJFCCPGGFEN.SetAttribute("trigger_time", IKNMNCMPEJI.ToString());
		JJFCCPGGFEN.SetAttribute("is_once_turn_trigger", IsOnceTurnTrigger.ToString());
		JJFCCPGGFEN.SetAttribute("is_incomplete_trigger", IsIncompleteTrigger.ToString());
		JJFCCPGGFEN.SetAttribute("is_initial_trigger", IsInitialTrigger.ToString());
		JJFCCPGGFEN.SetAttribute("first_round_check", FirstRoundCheck.ToString());
		if (!LIPMLLHIBKH)
		{
			IFEGPJOAAAD(JLAKIDBEJPC, JJFCCPGGFEN);
		}
		LevelTriggerEventBase[] componentsInChildren = gameObject.GetComponentsInChildren<LevelTriggerEventBase>();
		if ((componentsInChildren == null || componentsInChildren.Length == 0) && !HAEDHDBFIFN)
		{
			LoggerHelper.Error(gameObject.name + "上没有挂在事件");
		}
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].DMCHJPCBMNL(LLDKCAAJPLP.NOBENDIIKFJ++, JLAKIDBEJPC, JJFCCPGGFEN);
		}
		return LGDINJHBNNH(JJFCCPGGFEN, IHCHOJFOAAJ);
	}

	public virtual bool FBAPEANECNI(int HFNCKCDIOBI, XmlDocument JLAKIDBEJPC, XmlNode IIHMKDNGOAA)
	{
		return true;
	}

	private static string FCOPCKJJLKG(GACMNMBCPMD PAPJDGEPNMB)
	{
		string result = "未知触发器";
		switch (PAPJDGEPNMB)
		{
		case GACMNMBCPMD.eTriggerByEnterArea:
			result = "区域经过触发器";
			break;
		case GACMNMBCPMD.eTriggerByDeath:
			result = "怪物死亡触发器";
			break;
		case GACMNMBCPMD.eTriggerOnStart:
			result = "开场触发器";
			break;
		case GACMNMBCPMD.eTriggerStronghold:
			result = "据点触发器";
			break;
		case GACMNMBCPMD.eTriggerStrongholdClear:
			result = "据点清除触发器";
			break;
		case GACMNMBCPMD.eTriggerSpawnSLGClear:
			result = "怪物生成清除触发器";
			break;
		case GACMNMBCPMD.eTriggerTurnCounter:
			result = "回合计数触发器";
			break;
		case GACMNMBCPMD.eTriggerByStayArea:
			result = "区域停留触发器";
			break;
		case GACMNMBCPMD.eTriggerByFriendDeath:
			result = "我方死亡触发器（废弃）";
			break;
		case GACMNMBCPMD.eTriggerCounter:
			result = "计数触发器";
			break;
		case GACMNMBCPMD.eTriggerCharaDeath:
			result = "我方死亡触发器";
			break;
		case GACMNMBCPMD.eTriggerWatchRoleProperty:
			result = "人物属性监视触发器";
			break;
		case GACMNMBCPMD.eTriggerSpecialCmd:
			result = "特殊命令触发器";
			break;
		case GACMNMBCPMD.eTriggerPlayerCounter:
			result = "玩家回合计数触发器";
			break;
		case GACMNMBCPMD.eTriggerFactionMemberCounterTrigger:
			result = "指定阵营在场人数触发器";
			break;
		case GACMNMBCPMD.eTriggerBeforeStart:
			result = "战前演出触发器";
			break;
		case GACMNMBCPMD.eTriggerDodgeCounter:
			result = "指定擦伤触发器";
			break;
		case GACMNMBCPMD.eTriggerPushRod:
			result = "机械推杆触发器";
			break;
		case GACMNMBCPMD.eTriggerConveyerBelt:
			result = "传送带触发器";
			break;
		case GACMNMBCPMD.eTriggerVerticalLift:
			result = "垂直梯触发器";
			break;
		case GACMNMBCPMD.eTriggerVariableConveyerBelt:
			result = "可变传送带触发器";
			break;
		case GACMNMBCPMD.eTriggerFragileCover:
			result = "巨型脆弱结构";
			break;
		case GACMNMBCPMD.eTriggerBuffLayer:
			result = "指定对象指定buff层数触发器";
			break;
		case GACMNMBCPMD.eTriggerRoleIncubation:
			result = "怪物蛋孵化触发器";
			break;
		case GACMNMBCPMD.eTriggerCampChangeCheck:
			result = "阵营转换触发器";
			break;
		case GACMNMBCPMD.eTriggerMultiPartBreak:
			result = "多部位单位部位摧毁触发器";
			break;
		case GACMNMBCPMD.eTriggerStrongholdChange:
			result = "据点指定所属触发器";
			break;
		case GACMNMBCPMD.eTriggerWeeklyPoint:
			result = "周常本积分判定触发器";
			break;
		case GACMNMBCPMD.eTriggerPortal:
			result = "传送门触发器";
			break;
		case GACMNMBCPMD.eTriggerBattleStart:
			result = "战斗开始引导触发器";
			break;
		case GACMNMBCPMD.eTriggerEasterEgg:
			result = "彩蛋触发器";
			break;
		case GACMNMBCPMD.eEnemyDieCountGuildwar:
			result = "子战场单位死亡触发器";
			break;
		}
		return result;
	}

	public virtual void FAGHHFMMNLH(BKMHGHJGIKD DMLAAAJAFLL)
	{
		mTriggerData = DMLAAAJAFLL;
		gameObject.name = FCOPCKJJLKG(mTriggerData.DAOOFNMLHNM);
		if (!DMLAAAJAFLL.ADFAFGDMBLM.Equals(string.Empty))
		{
			gameObject.name = DMLAAAJAFLL.ADFAFGDMBLM;
		}
		NKADKGAMLLJ = LLDKCAAJPLP.HNAPKAMIJCH++;
		gameObject.name = NKADKGAMLLJ + "#" + gameObject.name;
		bRepeatLimit = DMLAAAJAFLL.JKKFNBLBHKJ;
		maxTriggerCount = DMLAAAJAFLL.OMOEJIEGLDN;
		delayInMillionSecond = DMLAAAJAFLL.DHMKHOJAJAJ;
		stepId = DMLAAAJAFLL.HOGLBADKGOG;
		bSetTriggerPhrase = DMLAAAJAFLL.CNIFGGCOPEN;
		triggerTurn = DMLAAAJAFLL.APHJPDAFHHB;
		triggerPhrase = DMLAAAJAFLL.JAFOCAIINBM;
		CJHPHIAGJOA = DMLAAAJAFLL.CLDGNEODMCH;
		IKNMNCMPEJI = DMLAAAJAFLL.JGBFMBJDCFK;
		IsOnceTurnTrigger = DMLAAAJAFLL.HFEOELICIOG;
		IsIncompleteTrigger = DMLAAAJAFLL.LAGHKMHIECA;
		IsInitialTrigger = DMLAAAJAFLL.OMPBJDHFEMK;
		FirstRoundCheck = DMLAAAJAFLL.BJAPCOKAJGG;
		if (!Application.isPlaying)
		{
			List<BKMHGHJGIKD.ABMJIPNMLLM> list = DMLAAAJAFLL.EHGDMKALPBC();
			numOfRole = list.Count;
			roleObjs = new GameObject[numOfRole];
			for (int i = 0; i < numOfRole; i++)
			{
				BKMHGHJGIKD.ABMJIPNMLLM aBMJIPNMLLM = list.get_Item(i);
				roleObjs[i] = LLDKCAAJPLP.MLCEPHLBOHE(aBMJIPNMLLM.GPNEDNDNELJ, aBMJIPNMLLM.ALONANPAACD, aBMJIPNMLLM.IABCCMLDIBN);
			}
		}
	}

	private string CBEFFMDPJDC()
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

	private static void OAJLFFGMKHN(GameObject BAPMMLCJDCC, XmlElement FEGENBAFJIK, int BEOJPGCJIDF, XmlDocument JLAKIDBEJPC)
	{
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("Role");
		EnemyElement enemyElement = LLDKCAAJPLP.BDCONLHDDMK(BAPMMLCJDCC);
		int num = (int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + enemyElement.GroupIDs.get_Item(enemyElement.GroupIDs.Count - 1);
		xmlElement.SetAttribute("id", BEOJPGCJIDF.ToString());
		xmlElement.SetAttribute("role_id", enemyElement.ID.ToString());
		xmlElement.SetAttribute("grid_id", enemyElement.gridId.ToString());
		xmlElement.SetAttribute("group_id", num.ToString());
		FEGENBAFJIK.AppendChild(xmlElement);
	}

	protected virtual List<int> NABCKELIEKA()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < roleObjs.Length; i++)
		{
			if (roleObjs[i] == null)
			{
				Debug.LogError("仅提示：怪物组 - " + gameObject.name + " 存在空怪物组!");
				continue;
			}
			EnemyGroup component = roleObjs[i].GetComponent<EnemyGroup>();
			if (component != null)
			{
				list.Add(component.GroupID);
			}
		}
		return list;
	}
}
