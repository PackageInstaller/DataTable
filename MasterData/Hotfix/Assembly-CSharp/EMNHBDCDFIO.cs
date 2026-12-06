using System;
using System.Collections.Generic;
using UnityEngine;

public class EMNHBDCDFIO : OKAOCEOJGPC
{
	protected override void BCJGEMGONAK()
	{
		GFKBKBMMPCO.HODHNIDGMKD.set_Item(0, JOPHHGNACBO.BMPKMJAHGJB);
		List<Vector3> hODHNIDGMKD = GFKBKBMMPCO.HODHNIDGMKD;
		if (GFKBKBMMPCO.OJAFOIIABDA != OJAFOIIABDA.eNone)
		{
			if (hODHNIDGMKD.Count == 3 && Vector3.Distance(hODHNIDGMKD.get_Item(1), hODHNIDGMKD.get_Item(0)) < 1.8f)
			{
				BNKCLOJIPPL.Add(new GDLLINOFDEF(OGAHJJLDFAI, GFKBKBMMPCO.OJAFOIIABDA, GFKBKBMMPCO.GLIINMBDFHA, MOBHLOMHDDG: false, GFKBKBMMPCO));
				return;
			}
			hODHNIDGMKD.RemoveAt(hODHNIDGMKD.Count - 1);
		}
		List<Vector3> list = new List<Vector3>();
		bool flag = GFKBKBMMPCO.IFNOJDHHMIP == MEAGPCLNDAH.eIdle || GFKBKBMMPCO.IFNOJDHHMIP == MEAGPCLNDAH.eSkill;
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
				float num2 = Math.Min(magnitude2 * ((i == hODHNIDGMKD.Count - 2) ? 0.8f : 0.4f), 0.9f);
				Vector3 item = hODHNIDGMKD.get_Item(i) - vector.normalized * num;
				Vector3 item2 = hODHNIDGMKD.get_Item(i) + vector2.normalized * num2;
				list.Add(item);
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
		if (GFKBKBMMPCO.LOAMKFDBMPH == Vector3.zero && num3 == 0f && GFKBKBMMPCO.GLIINMBDFHA == null && GFKBKBMMPCO.GLIINMBDFHA == OGAHJJLDFAI.GLIINMBDFHA)
		{
			return;
		}
		Vector3 fEJNILNCPEL = JOPHHGNACBO.KEDKDBNFCJF;
		Vector3 vector3 = list.get_Item(1) - list.get_Item(0);
		vector3.y = 0f;
		vector3 = vector3.normalized;
		float num4 = GLOHNDDICHG.LCLBDHIFHHC(fEJNILNCPEL, vector3);
		AnimConfig animConfig = OGAHJJLDFAI.JILALONNJLE.KHEOJPKDDPJ;
		if (DBBMHJOOPKL(hODHNIDGMKD, list, num3))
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
			if (GFKBKBMMPCO.OJAFOIIABDA != OJAFOIIABDA.eNone)
			{
				BNKCLOJIPPL.Add(new JFKBMLOOCDE(OGAHJJLDFAI, list.get_Item(list.Count - 1), GFKBKBMMPCO.LOAMKFDBMPH, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
				BNKCLOJIPPL.Add(new JNJEOONEAPP(OGAHJJLDFAI, list.get_Item(list.Count - 1), GFKBKBMMPCO.LOAMKFDBMPH, null, GHKBODMCNCP: false, GFKBKBMMPCO));
				BNKCLOJIPPL.Add(new GDLLINOFDEF(OGAHJJLDFAI, GFKBKBMMPCO.OJAFOIIABDA, GFKBKBMMPCO.GLIINMBDFHA, MOBHLOMHDDG: false, GFKBKBMMPCO));
			}
			else
			{
				Vector3 vector7 = list.get_Item(list.Count - 1) - vector4;
				vector7.y = 0f;
				if (vector7.magnitude > JOPHHGNACBO.KHEOJPKDDPJ.WalkStopDistance)
				{
					Vector3 oPADFCOKLIM2 = list.get_Item(list.Count - 1) - vector7.normalized * JOPHHGNACBO.KHEOJPKDDPJ.WalkStopDistance;
					BNKCLOJIPPL.Add(new JFKBMLOOCDE(OGAHJJLDFAI, oPADFCOKLIM2, (num3 < 0.45f) ? GFKBKBMMPCO.LOAMKFDBMPH : vector7, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
				}
				float num7 = GLOHNDDICHG.LCLBDHIFHHC(vector7, GFKBKBMMPCO.LOAMKFDBMPH);
				if (flag && num7 > 100f)
				{
					BNKCLOJIPPL.Add(new PIFJBLHJBGO(OGAHJJLDFAI, list.get_Item(list.Count - 1), GFKBKBMMPCO.LOAMKFDBMPH, GFKBKBMMPCO.GLIINMBDFHA, GFKBKBMMPCO));
				}
				else
				{
					BNKCLOJIPPL.Add(new JNJEOONEAPP(OGAHJJLDFAI, list.get_Item(list.Count - 1), GFKBKBMMPCO.LOAMKFDBMPH, GFKBKBMMPCO.GLIINMBDFHA, flag, GFKBKBMMPCO));
				}
			}
		}
		else
		{
			float runStopDistance = JOPHHGNACBO.KHEOJPKDDPJ.RunStopDistance;
			Vector3 vector8 = JOPHHGNACBO.BMPKMJAHGJB;
			float num8 = (list.get_Item(1) - list.get_Item(0)).magnitude;
			bool flag2 = false;
			if (list.Count == 2)
			{
				BNKCLOJIPPL.Add(new OKKDOICKDMO(OGAHJJLDFAI, vector3, GFKBKBMMPCO));
			}
			for (int l = 1; l < list.Count - 1; l++)
			{
				Vector3 kJHBGFCCFCE2 = list.get_Item(l) - vector8;
				Vector3 vector9 = list.get_Item(l + 1) - list.get_Item(l);
				float num9 = Math.Min(animConfig.MaxTurnOffset, num8 * animConfig.TurnOffsetScale);
				if (l == 1)
				{
					Vector3 vector10 = list.get_Item(l) - kJHBGFCCFCE2.normalized * num9;
					float magnitude4 = (vector10 - OGAHJJLDFAI.JILALONNJLE.BMPKMJAHGJB).magnitude;
					if (JOPHHGNACBO.KHEOJPKDDPJ.MinRunStartDistance <= magnitude4)
					{
						BNKCLOJIPPL.Add(new OKKDOICKDMO(OGAHJJLDFAI, vector3, GFKBKBMMPCO));
						if (num9 < kJHBGFCCFCE2.magnitude)
						{
							BNKCLOJIPPL.Add(new CKDILANAPDK(OGAHJJLDFAI, vector10, kJHBGFCCFCE2, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
						}
					}
					else
					{
						flag2 = true;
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
					Vector3 oPADFCOKLIM3 = list.get_Item(l) - kJHBGFCCFCE2.normalized * num9;
					if (num9 < kJHBGFCCFCE2.magnitude)
					{
						BNKCLOJIPPL.Add(new CKDILANAPDK(OGAHJJLDFAI, oPADFCOKLIM3, kJHBGFCCFCE2, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
					}
				}
				float magnitude5 = vector9.magnitude;
				float num10 = Math.Min((l == list.Count - 2) ? Math.Max(magnitude5 - runStopDistance, 0f) : animConfig.MaxTurnOffset, magnitude5 * animConfig.TurnOffsetScale);
				Vector3 vector11 = list.get_Item(l) + vector9.normalized * num10;
				float num11 = Vector3.Distance(list.get_Item(l), vector11);
				if (flag2 && l == 1)
				{
					if (num11 > 0.05f)
					{
						BNKCLOJIPPL.Add(new GJELPCMCFPH(OGAHJJLDFAI, list.get_Item(l), vector11, GFKBKBMMPCO));
					}
					else
					{
						BNKCLOJIPPL.Add(new JFKBMLOOCDE(OGAHJJLDFAI, vector11, vector9.normalized, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
					}
				}
				else if (num11 > 0.05f)
				{
					BNKCLOJIPPL.Add(new DACALDFJFML(OGAHJJLDFAI, list.get_Item(l), vector11, GFKBKBMMPCO));
				}
				else
				{
					BNKCLOJIPPL.Add(new CKDILANAPDK(OGAHJJLDFAI, vector11, vector9.normalized, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
				}
				num8 = magnitude5;
				vector8 = vector11;
			}
			Vector3 vector12 = list.get_Item(list.Count - 1) - vector8;
			vector12.y = 0f;
			float magnitude6 = vector12.magnitude;
			float num12 = GLOHNDDICHG.LCLBDHIFHHC(vector12, GFKBKBMMPCO.LOAMKFDBMPH);
			if (GFKBKBMMPCO.OJAFOIIABDA != OJAFOIIABDA.eNone)
			{
				BNKCLOJIPPL.Add(new CKDILANAPDK(OGAHJJLDFAI, list.get_Item(list.Count - 1), GFKBKBMMPCO.LOAMKFDBMPH, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
				BNKCLOJIPPL.Add(new GDLLINOFDEF(OGAHJJLDFAI, GFKBKBMMPCO.OJAFOIIABDA, GFKBKBMMPCO.GLIINMBDFHA, MOBHLOMHDDG: true, GFKBKBMMPCO));
			}
			else if (flag || num12 > 45f)
			{
				if (magnitude6 >= runStopDistance)
				{
					Vector3 oPADFCOKLIM4 = list.get_Item(list.Count - 1) - vector12.normalized * runStopDistance;
					BNKCLOJIPPL.Add(new CKDILANAPDK(OGAHJJLDFAI, oPADFCOKLIM4, vector12, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
				}
				BNKCLOJIPPL.Add(new ALNOKHCKELC(OGAHJJLDFAI, list.get_Item(list.Count - 1), GFKBKBMMPCO.LOAMKFDBMPH, GFKBKBMMPCO.GLIINMBDFHA, GFKBKBMMPCO.GLIINMBDFHA != null || GFKBKBMMPCO.IFNOJDHHMIP == MEAGPCLNDAH.eSkill, GFKBKBMMPCO));
				ICIFKLCECDC.HEFNMPNECFI(DMOOGPNJBGB.RunStopThenSkill, GFKBKBMMPCO.GLIINMBDFHA == null && GFKBKBMMPCO.IFNOJDHHMIP == MEAGPCLNDAH.eSkill);
			}
			else
			{
				BNKCLOJIPPL.Add(new CKDILANAPDK(OGAHJJLDFAI, list.get_Item(list.Count - 1), vector12, GFKBKBMMPCO.IFNOJDHHMIP, GFKBKBMMPCO));
			}
		}
		EBENBJLCNBF();
	}

	protected virtual bool DBBMHJOOPKL(List<Vector3> PAHMFFGHPAP, List<Vector3> NIGBFLNEENF, float ILELGOOFCFG)
	{
		if (CMGOBCPAJAC(NIGBFLNEENF))
		{
			return ILELGOOFCFG < JOPHHGNACBO.KHEOJPKDDPJ.MaxWalkDistance + 1.8f;
		}
		return ILELGOOFCFG < JOPHHGNACBO.KHEOJPKDDPJ.MaxWalkDistance;
	}

	protected bool CMGOBCPAJAC(List<Vector3> NIGBFLNEENF)
	{
		if (NIGBFLNEENF.Count > 2)
		{
			AnimConfig animConfig = OGAHJJLDFAI.JILALONNJLE.KHEOJPKDDPJ;
			Vector3 vector = NIGBFLNEENF.get_Item(1);
			Vector3 vector2 = vector - JOPHHGNACBO.BMPKMJAHGJB;
			float num = Math.Min(val2: vector2.magnitude * animConfig.TurnOffsetScale, val1: animConfig.MaxTurnOffset);
			float magnitude = (vector - vector2.normalized * num - OGAHJJLDFAI.JILALONNJLE.BMPKMJAHGJB).magnitude;
			if (JOPHHGNACBO.KHEOJPKDDPJ.MinRunStartDistance > magnitude)
			{
				return true;
			}
		}
		return false;
	}
}
