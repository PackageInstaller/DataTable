using System;
using System.Collections.Generic;
using HT.Framework;
using UnityEngine;

public class FMMDCNIACJM(MCKDKOLAOEB NAKDHOEPBKA) : MCKDKOLAOEB.ANINKHPPHEN(NAKDHOEPBKA)
{
	private CBEACGEMDGP JCEMKMJHNCN;

	private Texture KJDFFCPFNPG;

	private Texture EGFDLJJPKBM;

	private List<KKJLBKHHMKJ> KGIMMGKCCKE = new List<KKJLBKHHMKJ>();

	private List<Type> HPPLFDACPKF = new List<Type>();

	private Vector2 DLIPHIOOBHI = Vector2.zero;

	private Vector2 POJGHJCLPKM = Vector2.zero;

	public override void CGECMKLPJAO()
	{
		JCEMKMJHNCN.OOBMAFNFHCM();
	}

	public override DCLOFOAMGCK NMPNBBMHDNH()
	{
		return DCLOFOAMGCK.Scene;
	}

	public override void LJBAPOOLLCD()
	{
		GUILayout.BeginHorizontal();
		GUI.contentColor = Color.white;
		if (GUILayout.Button(IBBCCIFKNNG("Refresh"), GUILayout.Width(80f), GUILayout.Height(20f)))
		{
			JCEMKMJHNCN.OOBMAFNFHCM();
			return;
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.BeginVertical("Box", GUILayout.Width(335f));
		GUI.contentColor = Color.yellow;
		GUILayout.Label(IBBCCIFKNNG("Hierarchy"), GUILayout.Height(20f));
		GUI.contentColor = Color.white;
		GUILayout.BeginHorizontal();
		GUILayout.Label(IBBCCIFKNNG("Search") + ":", GUILayout.Width(60f));
		JCEMKMJHNCN.OBPLOHMBJIO = GUILayout.TextField(JCEMKMJHNCN.OBPLOHMBJIO);
		if (GUILayout.Button(IBBCCIFKNNG("Search"), GUILayout.Width(60f)))
		{
			JCEMKMJHNCN.KNHPDIOIFFO(KGIMMGKCCKE);
		}
		GUILayout.EndHorizontal();
		DLIPHIOOBHI = GUILayout.BeginScrollView(DLIPHIOOBHI);
		if (JCEMKMJHNCN.BMMHDKPDNHF)
		{
			for (int i = 0; i < KGIMMGKCCKE.Count; i++)
			{
				KFPLJGFLICF(KGIMMGKCCKE.get_Item(i));
			}
		}
		else
		{
			for (int j = 0; j < JCEMKMJHNCN.IKOPBOECAFD.Count; j++)
			{
				HKHMAIGGIDJ(JCEMKMJHNCN.IKOPBOECAFD.get_Item(j), 0);
			}
		}
		GUILayout.EndScrollView();
		GUILayout.EndVertical();
		GUILayout.BeginVertical("Box", GUILayout.Width(335f));
		GUI.contentColor = Color.yellow;
		GUILayout.Label(IBBCCIFKNNG("Inspector"), GUILayout.Height(20f));
		GUI.contentColor = Color.white;
		if (JCEMKMJHNCN.NLLOKIEIFNF != null && (bool)JCEMKMJHNCN.NLLOKIEIFNF.KKGEHCPMFDC)
		{
			GUILayout.BeginHorizontal();
			JCEMKMJHNCN.FBCGEBABNJD = GUILayout.Toggle(JCEMKMJHNCN.FBCGEBABNJD, IBBCCIFKNNG("Add Component"), "Button");
			if (JCEMKMJHNCN.LLBOEJBNIED != null && GUILayout.Button(IBBCCIFKNNG("Delete Component")))
			{
				Gf2DebugManager.ANGLPNEHDMB(JCEMKMJHNCN.LLBOEJBNIED);
				JCEMKMJHNCN.NLLOKIEIFNF = JCEMKMJHNCN.NLLOKIEIFNF;
			}
			GUILayout.EndHorizontal();
		}
		POJGHJCLPKM = GUILayout.BeginScrollView(POJGHJCLPKM);
		if (JCEMKMJHNCN.NLLOKIEIFNF != null && (bool)JCEMKMJHNCN.NLLOKIEIFNF.KKGEHCPMFDC)
		{
			if (JCEMKMJHNCN.FBCGEBABNJD)
			{
				GUILayout.BeginHorizontal();
				GUILayout.Label(IBBCCIFKNNG("Search") + ":", GUILayout.Width(60f));
				JCEMKMJHNCN.HIMIDMFOJHB = GUILayout.TextField(JCEMKMJHNCN.HIMIDMFOJHB);
				if (GUILayout.Button(IBBCCIFKNNG("Search"), GUILayout.Width(60f)))
				{
					JCEMKMJHNCN.NHMGPIMICML(HPPLFDACPKF);
				}
				GUILayout.EndHorizontal();
				for (int k = 0; k < HPPLFDACPKF.Count; k++)
				{
					if (GUILayout.Button(HPPLFDACPKF.get_Item(k).FullName, "Label"))
					{
						JCEMKMJHNCN.NLLOKIEIFNF.KKGEHCPMFDC.AddComponent(HPPLFDACPKF.get_Item(k));
						JCEMKMJHNCN.NLLOKIEIFNF = JCEMKMJHNCN.NLLOKIEIFNF;
					}
				}
			}
			else
			{
				for (int l = 0; l < JCEMKMJHNCN.OEJMCBJKCPO.Count; l++)
				{
					Component component = JCEMKMJHNCN.OEJMCBJKCPO.get_Item(l);
					if (!component)
					{
						continue;
					}
					GUILayout.BeginHorizontal();
					GUI.contentColor = Color.cyan;
					bool flag = JCEMKMJHNCN.LLBOEJBNIED == component;
					if (GUILayout.Toggle(flag, component.GetType().Name) != flag)
					{
						if (JCEMKMJHNCN.LLBOEJBNIED != component)
						{
							JCEMKMJHNCN.LLBOEJBNIED = component;
						}
						else
						{
							JCEMKMJHNCN.LLBOEJBNIED = null;
						}
					}
					GUILayout.FlexibleSpace();
					GUILayout.EndHorizontal();
					if (JCEMKMJHNCN.LLBOEJBNIED == component)
					{
						GUI.contentColor = Color.white;
						GUILayout.BeginVertical("Box");
						if (JCEMKMJHNCN.JOMCFOGAKJM != null)
						{
							JCEMKMJHNCN.JOMCFOGAKJM.BEGKLNCAFOL();
						}
						else
						{
							GUILayout.Label(IBBCCIFKNNG("No Debugger GUI!"));
						}
						GUILayout.EndVertical();
					}
				}
			}
		}
		GUILayout.EndScrollView();
		GUILayout.EndVertical();
		GUILayout.EndHorizontal();
	}

	public override void FAGHHFMMNLH()
	{
		JCEMKMJHNCN = new CBEACGEMDGP();
		KJDFFCPFNPG = Resources.Load<Texture>("Texture/Debug/Expand");
		EGFDLJJPKBM = Resources.Load<Texture>("Texture/Debug/Retract");
	}

	private void KFPLJGFLICF(KKJLBKHHMKJ LLJMDMEOLKJ)
	{
		GUILayout.BeginHorizontal();
		Color contentColor;
		if ((bool)LLJMDMEOLKJ.KKGEHCPMFDC)
		{
			contentColor = (LLJMDMEOLKJ.KKGEHCPMFDC.activeSelf ? Color.cyan : Color.gray);
		}
		else
		{
			contentColor = Color.red;
		}
		GUI.contentColor = contentColor;
		bool flag = JCEMKMJHNCN.NLLOKIEIFNF == LLJMDMEOLKJ;
		if (GUILayout.Toggle(flag, LLJMDMEOLKJ.MOLMKCBPIAH) != flag)
		{
			if (JCEMKMJHNCN.NLLOKIEIFNF != LLJMDMEOLKJ)
			{
				JCEMKMJHNCN.NLLOKIEIFNF = LLJMDMEOLKJ;
			}
			else
			{
				JCEMKMJHNCN.NLLOKIEIFNF = null;
			}
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		if (JCEMKMJHNCN.NLLOKIEIFNF == LLJMDMEOLKJ && (bool)LLJMDMEOLKJ.KKGEHCPMFDC)
		{
			GUILayout.BeginVertical("Box");
			GUILayout.BeginHorizontal();
			GUI.enabled = LLJMDMEOLKJ.MOLMKCBPIAH != "HTFramework";
			GUI.contentColor = (LLJMDMEOLKJ.KKGEHCPMFDC.activeSelf ? Color.white : Color.gray);
			bool flag2 = GUILayout.Toggle(LLJMDMEOLKJ.KKGEHCPMFDC.activeSelf, IBBCCIFKNNG("Active"));
			if (flag2 != LLJMDMEOLKJ.KKGEHCPMFDC.activeSelf)
			{
				LLJMDMEOLKJ.KKGEHCPMFDC.SetActive(flag2);
			}
			GUILayout.FlexibleSpace();
			GUI.enabled = true;
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label(IBBCCIFKNNG("Tag") + ": " + LLJMDMEOLKJ.KKGEHCPMFDC.tag);
			GUILayout.Label(IBBCCIFKNNG("Layer") + ": " + LLJMDMEOLKJ.MPGDGALNHOB);
			GUILayout.EndHorizontal();
			GUILayout.EndVertical();
		}
	}

	private void HKHMAIGGIDJ(KKJLBKHHMKJ LLJMDMEOLKJ, int JJDBINEHHEK)
	{
		GUILayout.BeginHorizontal();
		Color contentColor;
		if ((bool)LLJMDMEOLKJ.KKGEHCPMFDC)
		{
			contentColor = (LLJMDMEOLKJ.KKGEHCPMFDC.activeSelf ? Color.cyan : Color.gray);
		}
		else
		{
			contentColor = Color.red;
		}
		GUI.contentColor = contentColor;
		if (LLJMDMEOLKJ.DPOGGFKLJLI.Count > 0)
		{
			GUILayout.Space(20 * JJDBINEHHEK);
			if (GUILayout.Button(LLJMDMEOLKJ.OEEANKAJDLH ? KJDFFCPFNPG : EGFDLJJPKBM, "Label", GUILayout.Width(16f), GUILayout.Height(16f)))
			{
				LLJMDMEOLKJ.OEEANKAJDLH = !LLJMDMEOLKJ.OEEANKAJDLH;
			}
		}
		else
		{
			GUILayout.Space(20 * JJDBINEHHEK + 20);
		}
		bool flag = JCEMKMJHNCN.NLLOKIEIFNF == LLJMDMEOLKJ;
		if (GUILayout.Toggle(flag, LLJMDMEOLKJ.MOLMKCBPIAH) != flag)
		{
			if (JCEMKMJHNCN.NLLOKIEIFNF != LLJMDMEOLKJ)
			{
				JCEMKMJHNCN.NLLOKIEIFNF = LLJMDMEOLKJ;
			}
			else
			{
				JCEMKMJHNCN.NLLOKIEIFNF = null;
			}
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		if (JCEMKMJHNCN.NLLOKIEIFNF == LLJMDMEOLKJ && (bool)LLJMDMEOLKJ.KKGEHCPMFDC)
		{
			GUILayout.BeginVertical("Box");
			GUILayout.BeginHorizontal();
			GUI.enabled = !LLJMDMEOLKJ.PHLPBEINEEB;
			GUI.contentColor = (LLJMDMEOLKJ.KKGEHCPMFDC.activeSelf ? Color.white : Color.gray);
			bool flag2 = GUILayout.Toggle(LLJMDMEOLKJ.KKGEHCPMFDC.activeSelf, IBBCCIFKNNG("Active"));
			if (flag2 != LLJMDMEOLKJ.KKGEHCPMFDC.activeSelf)
			{
				LLJMDMEOLKJ.KKGEHCPMFDC.SetActive(flag2);
			}
			GUILayout.FlexibleSpace();
			GUI.enabled = true;
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label(IBBCCIFKNNG("Tag") + ": " + LLJMDMEOLKJ.KKGEHCPMFDC.tag);
			GUILayout.Label(IBBCCIFKNNG("Layer") + ": " + LLJMDMEOLKJ.MPGDGALNHOB);
			GUILayout.EndHorizontal();
			GUILayout.EndVertical();
		}
		if (LLJMDMEOLKJ.OEEANKAJDLH)
		{
			for (int i = 0; i < LLJMDMEOLKJ.DPOGGFKLJLI.Count; i++)
			{
				HKHMAIGGIDJ(LLJMDMEOLKJ.DPOGGFKLJLI.get_Item(i), JJDBINEHHEK + 1);
			}
		}
	}
}
