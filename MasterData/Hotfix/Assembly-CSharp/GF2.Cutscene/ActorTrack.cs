using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[Serializable]
[TrackColor(123f / 255f, 104f / 255f, 14f / 15f)]
[DisplayName("演员轨道")]
[TrackBindingType(typeof(CutsceneInstance))]
[MenuCategory("SLG演出系统")]
public class ActorTrack : TrackAsset
{
	public bool isRuntimeRole;

	public int actorID;

	public CMDLOBKLNHP m_SetActorIsActiveType;

	public HFFCHJANBHC m_SetActorNotActiveType;

	public bool isAlly;

	public IMIPKEGHHMP m_playerRoleInternal;

	public MJDGGFCLNLM m_npcRoleInternal;

	public uint GridId;

	public uint LogicId;

	public int BuffId;

	public uint ClothId;

	public uint WeaponId;

	public ClothPartsDefine ClothPartsDefine;

	private long TriggerRoleId;

	private long OrderRoleId;

	public bool DontNeedRelease;

	public bool PassActorStateAfterShow;

	public bool GetActorStateBeforeShow;

	public int LODLevel = 1;

	public bool CustomShowShoes;

	public bool IsShowShoes;

	public string InternalActorPath;

	private void EMINGEBOBCA()
	{
		ClothPartsDefine = new ClothPartsDefine();
	}

	private uint FBCJKCHGGDH(uint CBNKDKNCJHI)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(LogicId, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0u;
		}
		if (ClothId == 0)
		{
			return dataById.LOOJIMMPAKK;
		}
		if (dataById.AAJCEDDLHAD.Contains(ClothId))
		{
			return ClothId;
		}
		return dataById.LOOJIMMPAKK;
	}

	public void KKPBDACCBHF(IPMMENMINMA BJNGHCLFJAL)
	{
		switch (m_SetActorIsActiveType)
		{
		case CMDLOBKLNHP.None:
			break;
		case CMDLOBKLNHP.Point:
		{
			NCNLJOAEJGK jCMPGFFGENB = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(GridId);
			if (!(Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OPBKGIGJJMN(jCMPGFFGENB) is HCMEGELGGDA hCMEGELGGDA2))
			{
				BJNGHCLFJAL.PDECNAOGBDP();
				break;
			}
			isAlly = hCMEGELGGDA2.HPMLIOLJFFH == StageSide.Player1;
			if (isAlly)
			{
				m_playerRoleInternal = (IMIPKEGHHMP)hCMEGELGGDA2;
			}
			else
			{
				m_npcRoleInternal = (MJDGGFCLNLM)hCMEGELGGDA2;
			}
			BJNGHCLFJAL.HMDEFCBIKCH(hCMEGELGGDA2);
			break;
		}
		case CMDLOBKLNHP.Order:
		{
			List<GEDOJPFMCMG> list = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.GNHCPMOBOMB(StageSide.Player1, list);
			foreach (GEDOJPFMCMG item in list)
			{
				if (item is HCMEGELGGDA hCMEGELGGDA3 && BJNGHCLFJAL.CMNEBFLIJIB(hCMEGELGGDA3.GPNEDNDNELJ) && !hCMEGELGGDA3.LADOMFNPHAO)
				{
					isAlly = hCMEGELGGDA3.HPMLIOLJFFH == StageSide.Player1;
					if (isAlly)
					{
						m_playerRoleInternal = (IMIPKEGHHMP)hCMEGELGGDA3;
					}
					else
					{
						m_npcRoleInternal = (MJDGGFCLNLM)hCMEGELGGDA3;
					}
					OrderRoleId = hCMEGELGGDA3.GPNEDNDNELJ;
					BJNGHCLFJAL.HMDEFCBIKCH(hCMEGELGGDA3);
					global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list);
					return;
				}
			}
			OrderRoleId = -1L;
			BJNGHCLFJAL.PDECNAOGBDP();
			global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list);
			break;
		}
		case CMDLOBKLNHP.Trigger:
			TriggerRoleId = BJNGHCLFJAL.KOCNHOGHFBM();
			if (TriggerRoleId != -1)
			{
				HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(TriggerRoleId);
				isAlly = hCMEGELGGDA.HPMLIOLJFFH == StageSide.Player1;
				if (isAlly)
				{
					m_playerRoleInternal = (IMIPKEGHHMP)hCMEGELGGDA;
				}
				else
				{
					m_npcRoleInternal = (MJDGGFCLNLM)hCMEGELGGDA;
				}
				BJNGHCLFJAL.HMDEFCBIKCH(hCMEGELGGDA);
			}
			else
			{
				BJNGHCLFJAL.PDECNAOGBDP();
			}
			break;
		}
	}

	public void NCCIFHMDAGJ(IPMMENMINMA BJNGHCLFJAL)
	{
		switch (m_SetActorNotActiveType)
		{
		case HFFCHJANBHC.Gun:
		{
			PCODPEIDJAH dataById5 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(LogicId);
			uint num2 = FBCJKCHGGDH(LogicId);
			OOEDOMCFFAM dataById6 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num2);
			BJNGHCLFJAL.HMDEFCBIKCH(dataById6.DHHOFLAJEIH, KILFKLJOMJK(dataById5.FBCJAAKEGHB));
			break;
		}
		case HFFCHJANBHC.PresetGun:
		{
			HAGAKAADOFL dataById2 = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(LogicId);
			OOEDOMCFFAM dataById3;
			if (dataById2.NFNNCOGKONI != 0)
			{
				dataById3 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById2.NFNNCOGKONI);
			}
			else
			{
				PCODPEIDJAH dataById4 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById2.PLGPDIPMBIF);
				dataById3 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById4.LOOJIMMPAKK);
			}
			BJNGHCLFJAL.HMDEFCBIKCH(dataById3.DHHOFLAJEIH, KILFKLJOMJK(dataById2.FBCJAAKEGHB), BIIAGJHFIOO(dataById2));
			break;
		}
		case HFFCHJANBHC.Enemy:
			BJNGHCLFJAL.HMDEFCBIKCH(LogicId);
			break;
		case HFFCHJANBHC.EnemyMulti:
			BJNGHCLFJAL.JBFDHHGJNME(LogicId);
			break;
		case HFFCHJANBHC.DormGun:
		{
			uint pPGCGCIKIIF = NKKKFIOAAPC();
			BJNGHCLFJAL.HHEHNBGPLGI(pPGCGCIKIIF);
			break;
		}
		case HFFCHJANBHC.GunWithoutWeapon:
		{
			uint num = FBCJKCHGGDH(LogicId);
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num);
			BJNGHCLFJAL.HMDEFCBIKCH(dataById.DHHOFLAJEIH, 0u);
			break;
		}
		case HFFCHJANBHC.None:
			break;
		}
	}

	private uint KILFKLJOMJK(uint PHNFEPDDJIO)
	{
		if (WeaponId != 0)
		{
			return WeaponId;
		}
		return PHNFEPDDJIO;
	}

	protected override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject LLJMDMEOLKJ, TimelineClip LPGLJLFKGKP)
	{
		Debug.LogError(LLJMDMEOLKJ.name);
		return base.CreatePlayable(AGPJGJBJACB, LLJMDMEOLKJ, LPGLJLFKGKP);
	}

	private List<uint> BIIAGJHFIOO(HAGAKAADOFL JBBEPGIGPLF)
	{
		if (KILFKLJOMJK(JBBEPGIGPLF.FBCJAAKEGHB) != JBBEPGIGPLF.FBCJAAKEGHB)
		{
			return null;
		}
		return JBBEPGIGPLF.JGFJALEAGJM.ToList();
	}

	private uint NKKKFIOAAPC()
	{
		if (ClothId == 0)
		{
			return HOMJKCMHFCE.PJCFELKGNKN(LogicId).IHEHLPPCHEA;
		}
		return LKPKEOCIFAI.CJPJOENAHLN.GetDataById(ClothId).MMLHFJHBGHG;
	}

	public LIHKKCJNFNI IOOEPIHMDFP(GameObject LLJMDMEOLKJ)
	{
		if (isRuntimeRole)
		{
			switch (m_SetActorIsActiveType)
			{
			case CMDLOBKLNHP.Point:
			{
				NCNLJOAEJGK jCMPGFFGENB = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(GridId);
				if (!(Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OPBKGIGJJMN(jCMPGFFGENB) is HCMEGELGGDA iOJPEFJHEJM3))
				{
					return null;
				}
				return new MNLCOEFAPKJ(actorID, iOJPEFJHEJM3, DontNeedRelease, PassActorStateAfterShow, GetActorStateBeforeShow, LODLevel);
			}
			case CMDLOBKLNHP.Order:
				if (OrderRoleId != -1)
				{
					HCMEGELGGDA iOJPEFJHEJM2 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(OrderRoleId);
					return new MNLCOEFAPKJ(actorID, iOJPEFJHEJM2, DontNeedRelease, PassActorStateAfterShow, GetActorStateBeforeShow, LODLevel);
				}
				return null;
			case CMDLOBKLNHP.Trigger:
				if (TriggerRoleId != -1)
				{
					HCMEGELGGDA iOJPEFJHEJM = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(TriggerRoleId);
					return new MNLCOEFAPKJ(actorID, iOJPEFJHEJM, DontNeedRelease, PassActorStateAfterShow, GetActorStateBeforeShow, LODLevel);
				}
				return null;
			}
		}
		else
		{
			bool? pKADNNLDGKN = null;
			if (CustomShowShoes)
			{
				pKADNNLDGKN = IsShowShoes;
			}
			switch (m_SetActorNotActiveType)
			{
			case HFFCHJANBHC.None:
				return null;
			case HFFCHJANBHC.Gun:
			{
				isAlly = true;
				PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(LogicId);
				uint num = FBCJKCHGGDH(LogicId);
				OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num);
				return new MNLCOEFAPKJ(actorID, dataById.IHCHOJFOAAJ, dataById2.DHHOFLAJEIH, 0u, KILFKLJOMJK(dataById.FBCJAAKEGHB), isAlly, GridId, dataById2.IHCHOJFOAAJ, DontNeedRelease, PassActorStateAfterShow, GetActorStateBeforeShow, LODLevel, null, CELFCBHPJOK(), LPHAKJKCELJ: false, pKADNNLDGKN);
			}
			case HFFCHJANBHC.PresetGun:
			{
				isAlly = true;
				HAGAKAADOFL dataById5 = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(LogicId);
				OOEDOMCFFAM dataById6;
				if (dataById5.NFNNCOGKONI != 0)
				{
					dataById6 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById5.NFNNCOGKONI);
				}
				else
				{
					PCODPEIDJAH dataById7 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById5.PLGPDIPMBIF);
					dataById6 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById7.LOOJIMMPAKK);
				}
				return new MNLCOEFAPKJ(actorID, dataById5.PLGPDIPMBIF, dataById6.DHHOFLAJEIH, dataById5.GEHDGIPELJC, KILFKLJOMJK(dataById5.FBCJAAKEGHB), isAlly, GridId, dataById6.IHCHOJFOAAJ, DontNeedRelease, PassActorStateAfterShow, GetActorStateBeforeShow, LODLevel, BIIAGJHFIOO(dataById5), CELFCBHPJOK(), LPHAKJKCELJ: false, pKADNNLDGKN);
			}
			case HFFCHJANBHC.Enemy:
				isAlly = false;
				return MNLCOEFAPKJ.EAJEKGOBDFD(actorID, LogicId, isAlly, GridId, DontNeedRelease, PassActorStateAfterShow, GetActorStateBeforeShow, LODLevel);
			case HFFCHJANBHC.EnemyMulti:
				isAlly = false;
				return MNLCOEFAPKJ.OCCGECBCPPJ(actorID, LogicId, isAlly, GridId, DontNeedRelease, PassActorStateAfterShow, GetActorStateBeforeShow, LODLevel);
			case HFFCHJANBHC.DormGun:
			{
				uint iFBMOAGGCIL = NKKKFIOAAPC();
				return MNLCOEFAPKJ.JCECNNPBIFN(actorID, LogicId, isAlly, GridId, DontNeedRelease, PassActorStateAfterShow, GetActorStateBeforeShow, LODLevel, iFBMOAGGCIL, ClothId, CELFCBHPJOK(), pKADNNLDGKN);
			}
			case HFFCHJANBHC.GunWithoutWeapon:
			{
				isAlly = true;
				PCODPEIDJAH dataById3 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(LogicId);
				uint num2 = FBCJKCHGGDH(LogicId);
				OOEDOMCFFAM dataById4 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num2);
				return new MNLCOEFAPKJ(actorID, dataById3.IHCHOJFOAAJ, dataById4.DHHOFLAJEIH, 0u, 0u, isAlly, GridId, dataById4.IHCHOJFOAAJ, DontNeedRelease, PassActorStateAfterShow, GetActorStateBeforeShow, LODLevel, null, CELFCBHPJOK(), LPHAKJKCELJ: false, pKADNNLDGKN);
			}
			case HFFCHJANBHC.InternalGameObject:
			{
				GameObject gameObject = LLJMDMEOLKJ.transform.Find(InternalActorPath).gameObject;
				if (gameObject == null)
				{
					Debug.LogError("InternalGameObject配置错误");
					return null;
				}
				isAlly = true;
				return new MNLCOEFAPKJ(actorID, FBCJKCHGGDH(LogicId), gameObject, PassActorStateAfterShow, GetActorStateBeforeShow, GridId, LODLevel);
			}
			}
		}
		return null;
	}

	private Dictionary<uint, uint> CELFCBHPJOK()
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (ClothPartElement clothPartElement in ClothPartsDefine.ClothPartElements)
		{
			dictionary.IOBENOIMPFL(clothPartElement.PartGroupId, clothPartElement.PartId);
		}
		return dictionary;
	}
}
