using System;
using System.Collections.Generic;
using GF2.FixedMath;
using UnityEngine;

public class OKAOCEOJGPC : JHDMJAFMFLJ
{
	protected const float CACIGCCKNIG = 45f;

	protected const float BEPIMMEEGFO = 0.9f;

	protected const float DDDPNAPDEOE = 0.4f;

	protected const float GCCOBPCNJAJ = 0.8f;

	protected const float KDEIEHKHBNF = 0.45f;

	protected const float EHAGGNKKLED = 0.4f;

	protected override void HEDCNIKFCDC()
	{
		base.HEDCNIKFCDC();
		if (GFKBKBMMPCO.HODHNIDGMKD == null || GFKBKBMMPCO.HODHNIDGMKD.Count < 2)
		{
			Debug.LogError("无效的移动路径");
			MHIOJJOMPLN();
			return;
		}
		if (GFKBKBMMPCO.FPNEGMENADG)
		{
			Vector3 vector = GFKBKBMMPCO.HODHNIDGMKD.get_Item(1) - JOPHHGNACBO.BMPKMJAHGJB;
			float magnitude = vector.magnitude;
			float num = vector.x * GFKBKBMMPCO.LOAMKFDBMPH.x + vector.z * GFKBKBMMPCO.LOAMKFDBMPH.z;
			float num2 = ((GFKBKBMMPCO.IFNOJDHHMIP == MEAGPCLNDAH.eClimb || GFKBKBMMPCO.IFNOJDHHMIP == MEAGPCLNDAH.eTabbing) ? fix64.KPIDMNAKHIJ(OEOECJDKKGM.LCHIKOHPDMJ) : JOPHHGNACBO.KHEOJPKDDPJ.WalkStopDistance);
			if (magnitude < num2 + 0.1f || num < 0f)
			{
				MHIOJJOMPLN();
				return;
			}
		}
		BCJGEMGONAK();
	}

	protected virtual void BCJGEMGONAK()
	{
		GFKBKBMMPCO.HODHNIDGMKD.set_Item(0, JOPHHGNACBO.BMPKMJAHGJB);
		List<Vector3> list = new List<Vector3>();
		bool flag = GFKBKBMMPCO.GLIINMBDFHA == null || GFKBKBMMPCO.GLIINMBDFHA.MOBOMJOGPIK == null;
		bool flag2 = flag && GFKBKBMMPCO.IFNOJDHHMIP != MEAGPCLNDAH.eClimb;
		bool flag3 = GFKBKBMMPCO.IFNOJDHHMIP == MEAGPCLNDAH.eIdle || GFKBKBMMPCO.IFNOJDHHMIP == MEAGPCLNDAH.eSkill;
		List<Vector3> hODHNIDGMKD = GFKBKBMMPCO.HODHNIDGMKD;
		list.Add(hODHNIDGMKD.get_Item(0));
		for (int i = 1; i < hODHNIDGMKD.Count - 1; i++)
		{
			if (i == 1 || i == hODHNIDGMKD.Count - 2)
			{
				Vector3 vector = hODHNIDGMKD.get_Item(i) - hODHNIDGMKD.get_Item(i - 1);
				float magnitude = vector.magnitude;
				Vector3 vector2 = hODHNIDGMKD.get_Item(i + 1) - hODHNIDGMKD.get_Item(i);
				float magnitude2 = vector2.magnitude;
				float num = Math.Min(magnitude * ((i == 1) ? 0.8f : 0.4f), 0.9f);
				float num2;
				if (!flag2 || i != hODHNIDGMKD.Count - 2)
				{
					num2 = Math.Min(magnitude2 * ((i == hODHNIDGMKD.Count - 2) ? 0.8f : 0.4f), 0.9f);
				}
				else
				{
					num2 = ((magnitude2 - JOPHHGNACBO.KHEOJPKDDPJ.RunStopDistance > 0f) ? Math.Min(magnitude2 * 0.8f, magnitude2 - JOPHHGNACBO.KHEOJPKDDPJ.RunStopDistance) : 0f);
				}
				Vector3 item = hODHNIDGMKD.get_Item(i) - vector.normalized * num;
				Vector3 item2 = hODHNIDGMKD.get_Item(i) + vector2.normalized * num2;
				if (num2 != 0f)
				{
					list.Add(item);
				}
				list.Add(item2);
			}
			else
			{
				list.Add(hODHNIDGMKD.get_Item(i));
			}
		}
		list.Add(hODHNIDGMKD.get_Item(hODHNIDGMKD.Count - 1));
		float num3 = Vector3.Distance(JOPHHGNACBO.BMPKMJAHGJB, list.get_Item(1));
		for (int j = 2; j < list.Count; j++)
		{
			num3 += Vector3.Distance(list.get_Item(j), list.get_Item(j - 1));
		}
		Vector3 fEJNILNCPEL = JOPHHGNACBO.KEDKDBNFCJF;
		Vector3 vector3 = list.get_Item(1) - list.get_Item(0);
		vector3.y = 0f;
		vector3 = vector3.normalized;
		AnimConfig animConfig = OGAHJJLDFAI.JILALONNJLE.KHEOJPKDDPJ;
		float num4 = GLOHNDDICHG.LCLBDHIFHHC(fEJNILNCPEL, vector3);
		if (num3 < JOPHHGNACBO.KHEOJPKDDPJ.MaxWalkDistance)
		{
			if (num4 > 45f)
			{
				BNKCLOJIPPL.Add(new PFLIBGJHPGJ(OGAHJJLDFAI, vector3, GFKBKBMMPCO));
			}
			else
			{
				BNKCLOJIPPL.Add(new HCPMOJKAJKN(OGAHJJLDFAI, GFKBKBMMPCO, vector3));
			}
			Vector3 vector4 = JOPHHGNACBO.BMPKMJAHGJB;
			float magnitude3 = (list.get_Item(1) - list.get_Item(0)).magnitude;
			for (int k = 1; k < list.Count - 1; k++)
			{
				Vector3 kJHBGFCCFCE = list.get_Item(k) - vector4;
				Vector3 vector5 = list.get_Item(k + 1) - list.get_Item(k);
				float num5 = Math.Min(animConfig.MaxTurnOffset, magnitude3 * animConfig.TurnOffsetScale);
				if (num5 < kJHBGFCCFCE.magnitude)
				{
					Vector3 oPADFCOKLIM = list.get_Item(k) - kJHBGFCCFCE.normalized * num5;
					BNKCLOJIPPL.Add(new JFKBMLOOCDE(OGAHJJLDFAI, oPADFCOKLIM, kJHBGFCCFCE, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
				}
				magnitude3 = vector5.magnitude;
				float num6 = Math.Min(animConfig.MaxTurnOffset, magnitude3 * animConfig.TurnOffsetScale);
				Vector3 vector6 = list.get_Item(k) + vector5.normalized * num6;
				BNKCLOJIPPL.Add(new GJELPCMCFPH(OGAHJJLDFAI, list.get_Item(k), vector6, GFKBKBMMPCO));
				vector4 = vector6;
			}
			Vector3 vector7 = list.get_Item(list.Count - 1) - vector4;
			vector7.y = 0f;
			if (vector7.magnitude > JOPHHGNACBO.KHEOJPKDDPJ.WalkStopDistance)
			{
				Vector3 oPADFCOKLIM2 = list.get_Item(list.Count - 1) - vector7.normalized * JOPHHGNACBO.KHEOJPKDDPJ.WalkStopDistance;
				BNKCLOJIPPL.Add(new JFKBMLOOCDE(OGAHJJLDFAI, oPADFCOKLIM2, (num3 < 0.45f) ? GFKBKBMMPCO.LOAMKFDBMPH : vector7, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
			}
			float num7 = GLOHNDDICHG.LCLBDHIFHHC(vector7, GFKBKBMMPCO.LOAMKFDBMPH);
			if (flag3 && num7 > 100f && !flag2)
			{
				BNKCLOJIPPL.Add(new PIFJBLHJBGO(OGAHJJLDFAI, list.get_Item(list.Count - 1), GFKBKBMMPCO.LOAMKFDBMPH, GFKBKBMMPCO.GLIINMBDFHA, GFKBKBMMPCO));
			}
			else
			{
				BNKCLOJIPPL.Add(new JNJEOONEAPP(OGAHJJLDFAI, list.get_Item(list.Count - 1), GFKBKBMMPCO.LOAMKFDBMPH, GFKBKBMMPCO.GLIINMBDFHA, flag3, GFKBKBMMPCO));
			}
		}
		else
		{
			float num8 = 0.4f;
			if (flag2)
			{
				if (flag)
				{
					num8 = JOPHHGNACBO.KHEOJPKDDPJ.RunStopDistance;
				}
				else
				{
					num8 = (GFKBKBMMPCO.GLIINMBDFHA.MOBOMJOGPIK.FLCALEBFJAH ? JOPHHGNACBO.KHEOJPKDDPJ.LCRunStopDistance : JOPHHGNACBO.KHEOJPKDDPJ.HCRunStopDistance);
				}
			}
			Vector3 vector8 = JOPHHGNACBO.BMPKMJAHGJB;
			float num9 = (list.get_Item(1) - list.get_Item(0)).magnitude;
			bool flag4 = false;
			if (list.Count == 2)
			{
				BNKCLOJIPPL.Add(new OKKDOICKDMO(OGAHJJLDFAI, vector3, GFKBKBMMPCO));
			}
			for (int l = 1; l < list.Count - 1; l++)
			{
				Vector3 kJHBGFCCFCE2 = list.get_Item(l) - vector8;
				Vector3 vector9 = list.get_Item(l + 1) - list.get_Item(l);
				float num10 = Math.Min(animConfig.MaxTurnOffset, num9 * animConfig.TurnOffsetScale);
				if (l == 1)
				{
					Vector3 vector10 = list.get_Item(l) - kJHBGFCCFCE2.normalized * num10;
					float magnitude4 = (vector10 - OGAHJJLDFAI.JILALONNJLE.BMPKMJAHGJB).magnitude;
					if (JOPHHGNACBO.KHEOJPKDDPJ.MinRunStartDistance <= magnitude4)
					{
						BNKCLOJIPPL.Add(new OKKDOICKDMO(OGAHJJLDFAI, vector3, GFKBKBMMPCO));
						if (num10 < kJHBGFCCFCE2.magnitude)
						{
							BNKCLOJIPPL.Add(new CODODIBMABP(OGAHJJLDFAI, vector10, kJHBGFCCFCE2, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
						}
					}
					else
					{
						flag4 = true;
						if (num4 > 45f)
						{
							BNKCLOJIPPL.Add(new PFLIBGJHPGJ(OGAHJJLDFAI, vector3, GFKBKBMMPCO));
						}
						else
						{
							BNKCLOJIPPL.Add(new HCPMOJKAJKN(OGAHJJLDFAI, GFKBKBMMPCO, vector3));
						}
						BNKCLOJIPPL.Add(new ECONLDJBPIK(OGAHJJLDFAI, vector10, kJHBGFCCFCE2, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
					}
				}
				else
				{
					Vector3 oPADFCOKLIM3 = list.get_Item(l) - kJHBGFCCFCE2.normalized * num10;
					if (num10 < kJHBGFCCFCE2.magnitude)
					{
						BNKCLOJIPPL.Add(new CODODIBMABP(OGAHJJLDFAI, oPADFCOKLIM3, kJHBGFCCFCE2, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
					}
				}
				float magnitude5 = vector9.magnitude;
				float num11 = Math.Min(((l == list.Count - 2) & flag2) ? Math.Max(magnitude5 - num8, 0f) : animConfig.MaxTurnOffset, magnitude5 * animConfig.TurnOffsetScale);
				Vector3 vector11 = list.get_Item(l) + vector9.normalized * num11;
				float num12 = Vector3.Distance(list.get_Item(l), vector11);
				if (flag4 && l == 1)
				{
					if (num12 > 0.05f)
					{
						BNKCLOJIPPL.Add(new GJELPCMCFPH(OGAHJJLDFAI, list.get_Item(l), vector11, GFKBKBMMPCO));
					}
					else
					{
						BNKCLOJIPPL.Add(new JFKBMLOOCDE(OGAHJJLDFAI, vector11, vector9.normalized, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
					}
				}
				else if (num12 > 0.05f)
				{
					BNKCLOJIPPL.Add(new DACALDFJFML(OGAHJJLDFAI, list.get_Item(l), vector11, GFKBKBMMPCO));
				}
				else
				{
					BNKCLOJIPPL.Add(new CODODIBMABP(OGAHJJLDFAI, vector11, vector9.normalized, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
				}
				num9 = magnitude5;
				vector8 = vector11;
			}
			Vector3 vector12 = list.get_Item(list.Count - 1) - vector8;
			vector12.y = 0f;
			float magnitude6 = vector12.magnitude;
			float num13 = GLOHNDDICHG.LCLBDHIFHHC(vector12, GFKBKBMMPCO.LOAMKFDBMPH);
			if (flag3 || num13 > 45f)
			{
				if (magnitude6 >= num8)
				{
					Vector3 oPADFCOKLIM4 = list.get_Item(list.Count - 1) - vector12.normalized * num8;
					BNKCLOJIPPL.Add(new CODODIBMABP(OGAHJJLDFAI, oPADFCOKLIM4, vector12, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
				}
				if (!flag2 && num13 > 45f)
				{
					BNKCLOJIPPL.Add(new PEMEKJOCHNG(OGAHJJLDFAI, list.get_Item(list.Count - 1), GFKBKBMMPCO.LOAMKFDBMPH, GFKBKBMMPCO.GLIINMBDFHA, GFKBKBMMPCO));
				}
				else
				{
					BNKCLOJIPPL.Add(new JABCNNBCDHJ(OGAHJJLDFAI, list.get_Item(list.Count - 1), flag3 ? GFKBKBMMPCO.LOAMKFDBMPH : vector12, GFKBKBMMPCO.GLIINMBDFHA, GFKBKBMMPCO.GLIINMBDFHA != null, GFKBKBMMPCO));
					ICIFKLCECDC.HEFNMPNECFI(DMOOGPNJBGB.RunStopThenSkill, GFKBKBMMPCO.GLIINMBDFHA == null && GFKBKBMMPCO.IFNOJDHHMIP == MEAGPCLNDAH.eSkill);
				}
			}
			else
			{
				BNKCLOJIPPL.Add(new CODODIBMABP(OGAHJJLDFAI, list.get_Item(list.Count - 1), vector12, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
			}
		}
		EBENBJLCNBF();
	}
}
