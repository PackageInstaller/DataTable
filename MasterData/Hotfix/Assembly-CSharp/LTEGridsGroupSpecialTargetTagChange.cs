using System;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTEGridsGroupSpecialTargetTagChange : LTESpecialTargetTagChange
{
	private static Dictionary<object, int> FNAOMECAEEC = new Dictionary<object, int>();

	private const string JICPDEPJFAD = "stronghold_id";

	private const string ICDAAKFEAKO = "speical_cmd_id";

	private const string MEINPFMIBHG = "TriggerRoot";

	private const string PKHMLLCHPLO = "AreaPoints";

	private const string KJGNLPCGAOP = "UseSelfGridPoints";

	private const string MIKEIJPJFEI = "SelfGridPointsGroupID";

	public LTBStronghold Stronghold;

	public LTBSpecialCmd SpecialCmd;

	public bool UseSelfGridPoints;

	public int SelfGridPointsGroupID;

	private BoxCollider OMGPFOHDEOC;

	private Vector2[] AEICLLPMBNN;

	private string DLAJGIMEIGO
	{
		get
		{
			string text = string.Empty;
			Vector2[] hCIOKMJFDAF = null;
			if (UseSelfGridPoints)
			{
				hCIOKMJFDAF = AEICLLPMBNN;
			}
			else if (Stronghold != null)
			{
				hCIOKMJFDAF = Stronghold.EOOFPGNPJEF();
			}
			else if (SpecialCmd != null)
			{
				hCIOKMJFDAF = SpecialCmd.EOOFPGNPJEF();
			}
			List<uint> list = LLDKCAAJPLP.GPDHHEIFGED(hCIOKMJFDAF);
			if (list.Count >= 1)
			{
				text += list.get_Item(0);
			}
			for (int i = 1; i < list.Count; i++)
			{
				text = text + ":" + list.get_Item(i);
			}
			return text;
		}
	}

	protected override IFFCNBNDFLM OKFIDNJMIKI => IFFCNBNDFLM.StrongHold;

	public LTEGridsGroupSpecialTargetTagChange()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private LTBSpecialCmd PKFOACDHBPC(int IHCHOJFOAAJ)
	{
		GameObject gameObject = GameObject.Find("TriggerRoot");
		if (gameObject != null)
		{
			LTBSpecialCmd[] componentsInChildren = gameObject.GetComponentsInChildren<LTBSpecialCmd>();
			foreach (LTBSpecialCmd lTBSpecialCmd in componentsInChildren)
			{
				if (lTBSpecialCmd.HEHPCAAMINJ == IHCHOJFOAAJ)
				{
					return lTBSpecialCmd;
				}
			}
		}
		return null;
	}

	private void IINJFEBIHDH(XmlElement JJFCCPGGFEN)
	{
		if (!(OMGPFOHDEOC == null))
		{
			XmlElement xmlElement = JJFCCPGGFEN.GetElementsByTagName("AreaPoints").get_ItemOf(0) as XmlElement;
			List<Vector3> list = new List<Vector3>();
			for (int i = 0; i < xmlElement.ChildNodes.Count; i++)
			{
				Vector2 vector = BKMHGHJGIKD.BKAKCOILECK(((XmlElement)xmlElement.ChildNodes.get_ItemOf(i)).GetAttribute("pos"));
				list.Add(new Vector3(vector.x, 0.1f, vector.y));
			}
			float y = BKMHGHJGIKD.EJGKDHBPJHO(xmlElement, "angle");
			List<Vector2> list2 = new List<Vector2>();
			for (int j = 0; j < list.Count; j++)
			{
				Vector3 vector2 = list.get_Item(j);
				list2.Add(new Vector2(vector2.x, vector2.z));
			}
			AEICLLPMBNN = list2.ToArray();
			if (OMGPFOHDEOC != null && list2.Count == 4)
			{
				float magnitude = (list2.get_Item(3) - list2.get_Item(0)).magnitude;
				float magnitude2 = (list2.get_Item(1) - list2.get_Item(0)).magnitude;
				Vector3 size = new Vector3(magnitude, 1f, magnitude2);
				Vector2 vector3 = (list2.get_Item(0) + list2.get_Item(1) + list2.get_Item(2) + list2.get_Item(3)) / 4f;
				OMGPFOHDEOC.transform.position = new Vector3(vector3.x, 0.1f, vector3.y);
				OMGPFOHDEOC.size = size;
			}
			OMGPFOHDEOC.transform.Rotate(new Vector3(0f, y, 0f));
		}
	}

	private LTBStronghold GHFJLAGMKIH(int IHCHOJFOAAJ)
	{
		GameObject gameObject = GameObject.Find("TriggerRoot");
		if (gameObject != null)
		{
			LTBStronghold[] componentsInChildren = gameObject.GetComponentsInChildren<LTBStronghold>();
			foreach (LTBStronghold lTBStronghold in componentsInChildren)
			{
				if (lTBStronghold.StrongholdId == IHCHOJFOAAJ || lTBStronghold.OldStrongholdID == IHCHOJFOAAJ)
				{
					return lTBStronghold;
				}
			}
		}
		return null;
	}

	private int AOOGCMLJGFM()
	{
		if (UseSelfGridPoints)
		{
			foreach (KeyValuePair<object, int> item in FNAOMECAEEC)
			{
				if (item.Key is int num && num == SelfGridPointsGroupID)
				{
					return item.Value;
				}
			}
			int count = FNAOMECAEEC.Count;
			FNAOMECAEEC.Add(SelfGridPointsGroupID, count);
			return count;
		}
		if (Stronghold != null)
		{
			if (FNAOMECAEEC.TryGetValue(Stronghold, out var value))
			{
				return value;
			}
			value = FNAOMECAEEC.Count;
			FNAOMECAEEC.Add(Stronghold, value);
			return value;
		}
		if (SpecialCmd != null)
		{
			if (FNAOMECAEEC.TryGetValue(SpecialCmd, out var value2))
			{
				return value2;
			}
			value2 = FNAOMECAEEC.Count;
			FNAOMECAEEC.Add(SpecialCmd, value2);
			return value2;
		}
		return -1;
	}

	protected override void OIGKDPHKIDK(XmlElement JJFCCPGGFEN)
	{
		if (JJFCCPGGFEN.HasAttribute("UseSelfGridPoints"))
		{
			UseSelfGridPoints = bool.Parse(JJFCCPGGFEN.GetAttribute("UseSelfGridPoints"));
		}
		if (UseSelfGridPoints)
		{
			if (JJFCCPGGFEN.HasAttribute("SelfGridPointsGroupID"))
			{
				SelfGridPointsGroupID = int.Parse(JJFCCPGGFEN.GetAttribute("SelfGridPointsGroupID"));
			}
		}
		else
		{
			int iHCHOJFOAAJ = 0;
			int iHCHOJFOAAJ2 = 0;
			if (JJFCCPGGFEN.HasAttribute("stronghold_id"))
			{
				iHCHOJFOAAJ = int.Parse(JJFCCPGGFEN.GetAttribute("stronghold_id"));
			}
			if (JJFCCPGGFEN.HasAttribute("speical_cmd_id"))
			{
				iHCHOJFOAAJ2 = int.Parse(JJFCCPGGFEN.GetAttribute("speical_cmd_id"));
			}
			Stronghold = GHFJLAGMKIH(iHCHOJFOAAJ);
			SpecialCmd = PKFOACDHBPC(iHCHOJFOAAJ2);
		}
		OMGPFOHDEOC = JGNNMBIJBAL();
		IINJFEBIHDH(JJFCCPGGFEN);
	}

	protected unsafe Vector2[] EOOFPGNPJEF()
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

	public override void JABBKKAPEGH()
	{
		JGNNMBIJBAL();
	}

	private BoxCollider JGNNMBIJBAL()
	{
		Transform transform = base.transform.Find("区域");
		base.transform.localPosition = Vector3.zero;
		if (transform == null)
		{
			GameObject gameObject = new GameObject("区域", typeof(BoxCollider));
			gameObject.transform.SetParent(base.transform, worldPositionStays: false);
			transform = gameObject.transform;
		}
		BoxCollider component = transform.GetComponent<BoxCollider>();
		if (component == null)
		{
			transform.gameObject.AddComponent<BoxCollider>();
		}
		return component;
	}

	protected override string JHKKNKAGODL()
	{
		return $"{AOOGCMLJGFM()},{DLAJGIMEIGO}";
	}

	protected override bool NPBGGGLFFCP(XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		AEICLLPMBNN = EOOFPGNPJEF();
		OMGPFOHDEOC = JGNNMBIJBAL();
		if (Stronghold != null)
		{
			JJFCCPGGFEN.SetAttribute("stronghold_id", Stronghold.StrongholdId.ToString());
		}
		if (SpecialCmd != null)
		{
			JJFCCPGGFEN.SetAttribute("speical_cmd_id", SpecialCmd.HEHPCAAMINJ.ToString());
		}
		JJFCCPGGFEN.SetAttribute("UseSelfGridPoints", UseSelfGridPoints.ToString());
		JJFCCPGGFEN.SetAttribute("SelfGridPointsGroupID", SelfGridPointsGroupID.ToString());
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("AreaPoints");
		for (int i = 0; i < AEICLLPMBNN.Length; i++)
		{
			XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("Point");
			xmlElement2.SetAttribute("pos", AEICLLPMBNN[i].ToString());
			xmlElement.AppendChild(xmlElement2);
		}
		xmlElement.SetAttribute("angle", OMGPFOHDEOC.transform.rotation.eulerAngles.y.ToString());
		JJFCCPGGFEN.AppendChild(xmlElement);
		return true;
	}

	public static void AGJCNBDHFKE()
	{
		FNAOMECAEEC.Clear();
	}
}
