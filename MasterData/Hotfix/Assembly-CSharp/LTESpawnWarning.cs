using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTESpawnWarning : LevelTriggerEventBase, INOIBBANPPM
{
	public List<PEHOEJELMKM> gridIds = new List<PEHOEJELMKM>();

	private List<GameObject> MEKEIOIDMNG = new List<GameObject>();

	public int Countdown = 1;

	public StageSide ReFlushCountdownStageSide = StageSide.Player1;

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", ((int)CHHGPAADHMN()).ToString());
		int num = 0;
		if (roleObjs.Length != 0 && roleObjs[0] != null)
		{
			num = (int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + roleObjs[0].GetComponent<EnemyGroup>().GroupID;
		}
		if (roleObjs.Length != 0 && roleObjs[0] == null)
		{
			Debug.LogError("仅提示：事件Role - " + gameObject.name + " 存在空配置!");
		}
		string text = string.Empty;
		foreach (PEHOEJELMKM gridId in gridIds)
		{
			if (gridId == null)
			{
				Debug.LogError("仅提示：事件Grid - " + gameObject.name + " 存在空配置!");
			}
			text += $"{gridId.IHCHOJFOAAJ}|{num}|{gridId.MICLJJNHJEA.x},{gridId.MICLJJNHJEA.y};";
		}
		text = text.Trim(';') + ":";
		text += $"{Countdown}|{ReFlushCountdownStageSide.ToString()}";
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", ((int)DACLEAEPDKJ()).ToString());
		XmlElement xmlElement = JLAKIDBEJPC.CreateElement("grids_id");
		foreach (PEHOEJELMKM gridId in gridIds)
		{
			XmlElement xmlElement2 = JLAKIDBEJPC.CreateElement("param");
			xmlElement2.SetAttribute("id", gridId.IHCHOJFOAAJ.ToString());
			xmlElement2.SetAttribute("size", $"{gridId.MICLJJNHJEA.x},{gridId.MICLJJNHJEA.y}");
			xmlElement2.SetAttribute("group_id", (gridId.BGNGHDPGLFL?.GroupID ?? 0).ToString());
			xmlElement.AppendChild(xmlElement2);
		}
		PLDPOFHAAMB.AppendChild(xmlElement);
		if (roleObjs.Length != 0 && roleObjs[0] != null)
		{
			int num = (int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + roleObjs[0].GetComponent<EnemyGroup>().GroupID;
			PLDPOFHAAMB.SetAttribute("group_id", num.ToString());
		}
		if (roleObjs.Length != 0 && roleObjs[0] == null)
		{
			Debug.LogError("仅提示：事件 - " + gameObject.name + " 存在空配置!");
		}
		PLDPOFHAAMB.SetAttribute("count_down", Countdown.ToString());
		XmlElement pLDPOFHAAMB = PLDPOFHAAMB;
		int reFlushCountdownStageSide = (int)ReFlushCountdownStageSide;
		pLDPOFHAAMB.SetAttribute("count_down_stage_side", reFlushCountdownStageSide.ToString());
		NPAGOCJANEN(PLDPOFHAAMB, PLDPOFHAAMB);
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}

	public void ALPGPMGMIMO(uint OGCDMPENHOI)
	{
		bool flag = false;
		foreach (PEHOEJELMKM gridId in gridIds)
		{
			if (gridId.IHCHOJFOAAJ == OGCDMPENHOI)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			gridIds.Add(new PEHOEJELMKM
			{
				IHCHOJFOAAJ = OGCDMPENHOI,
				MICLJJNHJEA = Vector2Int.one
			});
		}
		JGFMPCCCNGP();
	}

	protected virtual void AGNDKJCNIFL(ref string FJOHFBDLKDH)
	{
	}

	protected virtual KLIANLLDGJL CHHGPAADHMN()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		gridIds = BKMHGHJGIKD.LABCHJNMICM(JJFCCPGGFEN);
		JGFMPCCCNGP();
		int dONIJOKCEHD = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "group_id");
		roleObjs = new GameObject[1];
		if (JJFCCPGGFEN.HasAttribute("group_id"))
		{
			roleObjs[0] = LLDKCAAJPLP.MLCEPHLBOHE(-1L, 0u, dONIJOKCEHD);
		}
		if (JJFCCPGGFEN.HasAttribute("count_down"))
		{
			Countdown = BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "count_down");
			ReFlushCountdownStageSide = (StageSide)BKMHGHJGIKD.MPLIAOHHMHE(JJFCCPGGFEN, "count_down_stage_side");
		}
		else
		{
			Countdown = 1;
			ReFlushCountdownStageSide = StageSide.Player1;
		}
		PIGAJNHJFFN(JJFCCPGGFEN);
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	protected virtual FNPCDMBDLHL DACLEAEPDKJ()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void JGFMPCCCNGP()
	{
		if (gridIds.Count > 0)
		{
			foreach (PEHOEJELMKM gridId in gridIds)
			{
				if (gridId != null && gridId.IHCHOJFOAAJ != 0 && LevelEditTool.Instance.LMIIDBEPPIF.EFNOKNLJFLE(gridId.IHCHOJFOAAJ) != null)
				{
					GameObject gameObject = GNPBFBIGCJF();
					if (gameObject != null)
					{
						gameObject.gameObject.SetActive(value: true);
						gameObject.transform.parent = base.gameObject.transform;
						gameObject.transform.position = LevelEditTool.Instance.LMIIDBEPPIF.EFNOKNLJFLE(gridId.IHCHOJFOAAJ).DNDDFBCEICN;
						MEKEIOIDMNG.Add(gameObject);
					}
				}
			}
			return;
		}
		foreach (GameObject item in MEKEIOIDMNG)
		{
			item.SetActive(value: false);
		}
	}

	protected virtual void NPAGOCJANEN(XmlElement PBMIOFBFMIF, XmlElement EJAALEEGGAK)
	{
	}

	protected virtual void PIGAJNHJFFN(XmlElement BCKMLOCPKMD)
	{
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = DACLEAEPDKJ();
		DACLEAEPDKJ();
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	private unsafe GameObject GNPBFBIGCJF()
	{
		//IL_0005: Invalid comparison between Unknown and F4
		if (!((float)/*Error near IL_0007: Stack underflow*/ > 0.04372523f))
		{
			_ = *(byte*)10;
			/*Error near IL_000a: Unknown opcode: 0xCD*/;
		}
		/*Error near IL_0045: Read out of bounds.*/;
	}
}
