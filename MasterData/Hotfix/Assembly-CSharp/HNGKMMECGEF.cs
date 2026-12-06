using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class HNGKMMECGEF : KNENPGBDCJE
{
	public const int DMOPCJDHMPL = 100;

	public Vector3 AFEANGCIHIP;

	public Quaternion JLNMCCOHLLG;

	private Quaternion AODKNNHNBPE;

	private float IBADOMBCDIJ;

	private float KDLNJLNPEDM;

	private uint KNPCAMAAEEC;

	private List<uint> DLELGOMCHBP = new List<uint>();

	private float CEILBPHMKAE;

	private float IKKBKLPEELP;

	private Vector3 HMCHDLJNBNB;

	private Vector3 MNLKPBHKPBN;

	public bool PHMPAFCIINF;

	public bool ODMBIGKJGLA;

	private bool DPGFNAIKHAP()
	{
		if (DLELGOMCHBP.Count <= 0)
		{
			return false;
		}
		KNPCAMAAEEC = DLELGOMCHBP.get_Item(0);
		AFEANGCIHIP = Singleton<CCIBFPNNJGO>.Instance.BINOMJMGJPN(KNPCAMAAEEC).IIHMKDNGOAA.position;
		DLELGOMCHBP.RemoveAt(0);
		AFEANGCIHIP.y = IIHMKDNGOAA.position.y;
		if ((double)(AFEANGCIHIP - IIHMKDNGOAA.position).sqrMagnitude <= 0.01)
		{
			return DPGFNAIKHAP();
		}
		JLNMCCOHLLG = Quaternion.LookRotation(AFEANGCIHIP - IIHMKDNGOAA.position);
		AODKNNHNBPE = IIHMKDNGOAA.rotation;
		IBADOMBCDIJ = Quaternion.Angle(AODKNNHNBPE, JLNMCCOHLLG) / 360f;
		KDLNJLNPEDM = 0f;
		LoggerHelper.Info(IIHMKDNGOAA.gameObject.name + "移动开始，目标" + KNPCAMAAEEC);
		return true;
	}

	public void MIMACGKMFLF(uint INHGEPGMLOB)
	{
		DLELGOMCHBP.Clear();
		DLELGOMCHBP.Add(INHGEPGMLOB);
		if (DPGFNAIKHAP())
		{
			KFNJFGGPNCE.GKHFIMHFEOP.NMHPJGKAJGK = null;
			AKJAHNFLLBL aKJAHNFLLBL = Singleton<CCIBFPNNJGO>.Instance.BINOMJMGJPN(INHGEPGMLOB);
			aKJAHNFLLBL.NMHPJGKAJGK = KFNJFGGPNCE;
			KFNJFGGPNCE.GKHFIMHFEOP = aKJAHNFLLBL;
			PHMPAFCIINF = true;
			IGGPAILHDAB(ACKOOLJKGCD.OnStartMove);
		}
	}

	public void LJJBGPCFDIH(uint HLJFONCEDPP, float HDONKAAPFGN)
	{
		if (KFNJFGGPNCE != null && KFNJFGGPNCE.BHNDPDHFOFL != MIDCHPOCOAJ.IIFMFDHDHHP.Die)
		{
			AKJAHNFLLBL aKJAHNFLLBL = Singleton<CCIBFPNNJGO>.Instance.BINOMJMGJPN(HLJFONCEDPP);
			KFNJFGGPNCE.GKHFIMHFEOP.NMHPJGKAJGK = null;
			aKJAHNFLLBL.NMHPJGKAJGK = KFNJFGGPNCE;
			KFNJFGGPNCE.GKHFIMHFEOP = aKJAHNFLLBL;
			PHMPAFCIINF = false;
			ODMBIGKJGLA = true;
			IKKBKLPEELP = 0f;
			CEILBPHMKAE = HDONKAAPFGN;
			HMCHDLJNBNB = KFNJFGGPNCE.IIHMKDNGOAA.position;
			MNLKPBHKPBN = aKJAHNFLLBL.IIHMKDNGOAA.position;
			IGGPAILHDAB(ACKOOLJKGCD.OnStun);
		}
	}

	public override void PPDFDNHBAIB()
	{
	}

	public void BPDALEJBNMO(Vector3 DPAELDAPDIF)
	{
		DPAELDAPDIF.y = IIHMKDNGOAA.position.y;
		JLNMCCOHLLG = Quaternion.LookRotation(DPAELDAPDIF - IIHMKDNGOAA.position);
		AFEANGCIHIP = IIHMKDNGOAA.position;
		AODKNNHNBPE = IIHMKDNGOAA.rotation;
		IBADOMBCDIJ = Quaternion.Angle(AODKNNHNBPE, JLNMCCOHLLG) / 360f;
		KDLNJLNPEDM = 0f;
		PHMPAFCIINF = true;
		LoggerHelper.Info(IIHMKDNGOAA.gameObject.name + "旋转开始，目标" + AFEANGCIHIP);
		IGGPAILHDAB(ACKOOLJKGCD.OnStartMove);
	}

	public uint CGGBHPDECMG(List<uint> LJOKKHADJFE)
	{
		if (LJOKKHADJFE.Count <= 0)
		{
			LoggerHelper.Info("寻路错误返回结果应该至少有一个点");
			return ((MIDCHPOCOAJ)AGFOOEIJDHF).KPPMGLIFBPL;
		}
		if (LJOKKHADJFE.get_Item(LJOKKHADJFE.Count - 1) != ((MIDCHPOCOAJ)AGFOOEIJDHF).KPPMGLIFBPL && !Singleton<CCIBFPNNJGO>.Instance.PEMGEEGLOHD(LJOKKHADJFE.get_Item(LJOKKHADJFE.Count - 1)))
		{
			LoggerHelper.Info("寻路错误 最后点不可达" + LJOKKHADJFE.get_Item(LJOKKHADJFE.Count - 1));
			return ((MIDCHPOCOAJ)AGFOOEIJDHF).KPPMGLIFBPL;
		}
		DLELGOMCHBP.Clear();
		for (int i = 0; i < LJOKKHADJFE.Count; i++)
		{
			DLELGOMCHBP.Add(LJOKKHADJFE.get_Item(i));
			if (Singleton<CCIBFPNNJGO>.Instance.PEMGEEGLOHD(LJOKKHADJFE.get_Item(i)))
			{
				break;
			}
		}
		string arg = string.Join(", ", LJOKKHADJFE);
		string arg2 = string.Join(", ", DLELGOMCHBP);
		uint num = DLELGOMCHBP.get_Item(DLELGOMCHBP.Count - 1);
		LoggerHelper.Info(IIHMKDNGOAA.gameObject.name + $"寻路结果{arg}----行动路径{arg2}---地格占用{num}");
		if (DPGFNAIKHAP())
		{
			PHMPAFCIINF = true;
			IGGPAILHDAB(ACKOOLJKGCD.OnStartMove);
		}
		return num;
	}

	public override void ODMOPHHJKIN(float PHLIBECGKMO)
	{
		MIDCHPOCOAJ.IIFMFDHDHHP bHNDPDHFOFL = KFNJFGGPNCE.BHNDPDHFOFL;
		if (bHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Die)
		{
			return;
		}
		if (ODMBIGKJGLA)
		{
			IKKBKLPEELP += PHLIBECGKMO;
			float y = IIHMKDNGOAA.position.y;
			ODMBIGKJGLA = IKKBKLPEELP < CEILBPHMKAE;
			Vector3 position = ((!ODMBIGKJGLA) ? MNLKPBHKPBN : Vector3.Lerp(HMCHDLJNBNB, MNLKPBHKPBN, IKKBKLPEELP / CEILBPHMKAE));
			position.y = y;
			IIHMKDNGOAA.position = position;
		}
		else
		{
			if (bHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Stun || bHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Dash || !PHMPAFCIINF)
			{
				return;
			}
			AFEANGCIHIP.y = IIHMKDNGOAA.position.y;
			float num = HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Speed);
			float num2 = PHLIBECGKMO * num / 100f * 1.0392001f;
			if ((AFEANGCIHIP - IIHMKDNGOAA.position).sqrMagnitude <= num2 * num2)
			{
				IIHMKDNGOAA.position = AFEANGCIHIP;
			}
			else
			{
				IIHMKDNGOAA.position += (AFEANGCIHIP - IIHMKDNGOAA.position).normalized * num2;
			}
			KDLNJLNPEDM += PHLIBECGKMO;
			IIHMKDNGOAA.rotation = Quaternion.Slerp(AODKNNHNBPE, JLNMCCOHLLG, Mathf.Min(KDLNJLNPEDM / IBADOMBCDIJ, 1f));
			if ((double)(AFEANGCIHIP - IIHMKDNGOAA.position).sqrMagnitude <= 0.01 && KDLNJLNPEDM >= IBADOMBCDIJ)
			{
				Singleton<CCIBFPNNJGO>.Instance.DNOIKBMDEFH(FBHGKEFNKJO.OnEntityArriveTile, AGFOOEIJDHF, KNPCAMAAEEC);
				if (!DPGFNAIKHAP())
				{
					PHMPAFCIINF = false;
					LoggerHelper.Info(IIHMKDNGOAA.gameObject.name + "移动结束，目标" + ((MIDCHPOCOAJ)AGFOOEIJDHF).KPPMGLIFBPL);
					IGGPAILHDAB(ACKOOLJKGCD.OnEndMove, ((MIDCHPOCOAJ)AGFOOEIJDHF).KPPMGLIFBPL);
				}
			}
		}
	}

	public override void FAGHHFMMNLH()
	{
	}

	public override void EPAEMFLAKDN()
	{
		DLELGOMCHBP.Clear();
		PHMPAFCIINF = false;
		ODMBIGKJGLA = false;
	}
}
