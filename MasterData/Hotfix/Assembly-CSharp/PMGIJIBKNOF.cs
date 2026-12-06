using System;
using Cinemachine;
using DarkSpace;
using LogEngine;
using UnityEngine;

public class PMGIJIBKNOF : IBPJHEODHPC
{
	private readonly DzCameraActionEvent LPGPJAFCHNA;

	private readonly EOHGEIDHLGP AGJGCDIDOIH;

	private bool JAJKDPCKKFN;

	private DNJBEJGCEKM INKKHPFIFHM;

	private Vector3 LFAGDLCGPGH;

	private Vector3 AEHFNLLCKDE;

	private Transform MKCIBEHLLOP;

	private Transform BCJOCFGJIIN;

	private Vector3 BAALBHNHDFO;

	private Vector3 DGNHJNFBDLM;

	private float HJFJHEEGLBC;

	private void NCGMDFCIKFE()
	{
		Vector3 vector = LPGPJAFCHNA.FMDOBPFKHJH(FBHBBMAJFEB - DENGLLACCJK) * LPGPJAFCHNA.PosOffSet;
		Vector3 position = BCJOCFGJIIN.position;
		if (LPGPJAFCHNA.PosOffSet.magnitude < (BAALBHNHDFO + vector).magnitude)
		{
			Vector3 vector2 = LPGPJAFCHNA.PosOffSet - BAALBHNHDFO;
			BCJOCFGJIIN.position = position + vector2;
			BAALBHNHDFO = LPGPJAFCHNA.PosOffSet;
		}
		else
		{
			BAALBHNHDFO += vector;
			BCJOCFGJIIN.position = position + vector;
		}
		if ((BCJOCFGJIIN.position - LPGPJAFCHNA.TargetPos).sqrMagnitude < 0.001f)
		{
			LBKEJKENBKG = true;
		}
	}

	private void OHJAJOLNHNH()
	{
		if (!(FBHBBMAJFEB < 0f) || !(FBHBBMAJFEB > LPGPJAFCHNA.TaskEndTime))
		{
			Vector3 vector = LPGPJAFCHNA.FMDOBPFKHJH(FBHBBMAJFEB - DENGLLACCJK) * LPGPJAFCHNA.RotOffSet;
			Vector3 eulerAngles = MKCIBEHLLOP.localRotation.eulerAngles;
			if (LPGPJAFCHNA.RotOffSet.magnitude < (DGNHJNFBDLM + vector).magnitude)
			{
				Vector3 vector2 = LPGPJAFCHNA.RotOffSet - DGNHJNFBDLM;
				MKCIBEHLLOP.localRotation = Quaternion.Euler(eulerAngles + vector2);
				DGNHJNFBDLM = LPGPJAFCHNA.RotOffSet;
			}
			else
			{
				DGNHJNFBDLM += vector;
				MKCIBEHLLOP.localRotation = Quaternion.Euler(eulerAngles + vector);
			}
			if ((MKCIBEHLLOP.localRotation.eulerAngles - LPGPJAFCHNA.TargetRot).magnitude < 0.01f)
			{
				LBKEJKENBKG = true;
			}
		}
	}

	private void DGCOFDNPJML(DzCameraActionEvent KLDOHIFPHBH, CinemachineFramingTransposer MOBPOGFDAFE)
	{
		float num = KLDOHIFPHBH.FMDOBPFKHJH(FBHBBMAJFEB - DENGLLACCJK) * KLDOHIFPHBH.Distance;
		if (Mathf.Abs(HJFJHEEGLBC + num) >= Mathf.Abs(KLDOHIFPHBH.Distance))
		{
			MOBPOGFDAFE.m_CameraDistance = KLDOHIFPHBH.Distance;
			LBKEJKENBKG = true;
		}
		else
		{
			MOBPOGFDAFE.m_CameraDistance += num;
			HJFJHEEGLBC += num;
		}
	}

	public PMGIJIBKNOF(EOHGEIDHLGP DCNCKLOKFJM, DzCameraActionEvent INDMDCLFACE)
		: base(INDMDCLFACE.TaskStartTime, INDMDCLFACE.TaskEndTime)
	{
		LPGPJAFCHNA = INDMDCLFACE;
		AGJGCDIDOIH = DCNCKLOKFJM;
	}

	private void MPIAOFKJOIP()
	{
		JAJKDPCKKFN = true;
		MKCIBEHLLOP = AGJGCDIDOIH.MLLLDACLDOF();
		BCJOCFGJIIN = AGJGCDIDOIH.PAHPBBBPIBC;
		INKKHPFIFHM = AGJGCDIDOIH.CLNKIKJFFJM();
		LFAGDLCGPGH = BCJOCFGJIIN.position;
		AEHFNLLCKDE = MKCIBEHLLOP.eulerAngles;
		BAALBHNHDFO = Vector3.zero;
		DGNHJNFBDLM = Vector3.zero;
		HJFJHEEGLBC = 0f;
	}

	private void ODHFDAKGPLA()
	{
		switch (LPGPJAFCHNA.CameraActionType)
		{
		case DzCameraActionEvent.CameraAction.跟随目标:
			if (LPGPJAFCHNA.FollowType.Equals(DzCameraActionEvent.CameraFollowType.动态目标))
			{
				Tuple<Vector3, Vector3> tuple = (Tuple<Vector3, Vector3>)INKKHPFIFHM.NGKDJOAJPGD;
				MHADFDMKDPK(tuple.Item2);
			}
			else
			{
				MHADFDMKDPK();
			}
			break;
		case DzCameraActionEvent.CameraAction.位置变化:
			if (LPGPJAFCHNA.DzCameraTransformType.Equals(DzCameraActionEvent.DzTransformType.目标值))
			{
				LPGPJAFCHNA.PosOffSet = LPGPJAFCHNA.TargetPos - LFAGDLCGPGH;
			}
			else
			{
				LPGPJAFCHNA.TargetPos = LPGPJAFCHNA.PosOffSet + LFAGDLCGPGH;
			}
			break;
		case DzCameraActionEvent.CameraAction.角度变化:
			if (LPGPJAFCHNA.DzCameraTransformType.Equals(DzCameraActionEvent.DzTransformType.目标值))
			{
				LPGPJAFCHNA.RotOffSet = LPGPJAFCHNA.TargetRot - AEHFNLLCKDE;
			}
			else
			{
				LPGPJAFCHNA.TargetRot = AEHFNLLCKDE + LPGPJAFCHNA.RotOffSet;
			}
			break;
		}
	}

	private void MHADFDMKDPK(Vector3 KLFHHCGOFDB = default(Vector3))
	{
		LPGPJAFCHNA.DzCameraTransformType = DzCameraActionEvent.DzTransformType.目标值;
		switch (LPGPJAFCHNA.FollowType)
		{
		case DzCameraActionEvent.CameraFollowType.玩家:
			LPGPJAFCHNA.TargetPos = AGJGCDIDOIH.BJGCNJKPAGC.position;
			LPGPJAFCHNA.PosOffSet = LPGPJAFCHNA.TargetPos - LFAGDLCGPGH;
			break;
		case DzCameraActionEvent.CameraFollowType.房间中心:
		{
			int num = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.COAJIAIFHLN.FHLDLJFHCML.PPPFEEDEDIK();
			if (DMAIBPDOCDD.JOFCDBFLMNO.PLOMCILFBBK.BLKOEBLOPKK(num, out var FDDMBOMMIPI))
			{
				LPGPJAFCHNA.TargetPos = FDDMBOMMIPI.BKFONFKGBBN().DABFGEAIMIC();
				LPGPJAFCHNA.PosOffSet = LPGPJAFCHNA.TargetPos - LFAGDLCGPGH;
			}
			else
			{
				LoggerHelper.Error($"没有找到房间中心的id {num}");
				LBKEJKENBKG = true;
			}
			break;
		}
		case DzCameraActionEvent.CameraFollowType.动态目标:
			LPGPJAFCHNA.TargetPos = KLFHHCGOFDB;
			LPGPJAFCHNA.PosOffSet = LPGPJAFCHNA.TargetPos - LFAGDLCGPGH;
			break;
		case DzCameraActionEvent.CameraFollowType.进战传参:
		{
			if (JFCAJCAOFON(out var MDGKPNMCALN))
			{
				if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(MDGKPNMCALN, out var PLJIMODMACH2))
				{
					LPGPJAFCHNA.TargetPos = PLJIMODMACH2.DIMLPEDMIBI.EKJFIIHOJHE();
					LPGPJAFCHNA.PosOffSet = LPGPJAFCHNA.TargetPos - LFAGDLCGPGH;
				}
			}
			else
			{
				LoggerHelper.Error($"没有找到动态传参的id {MDGKPNMCALN}");
				LBKEJKENBKG = true;
			}
			break;
		}
		case DzCameraActionEvent.CameraFollowType.车:
		{
			if (DMAIBPDOCDD.LJDOEGJAKGD.HJCJMIMBNKL(out var BDCDDLKOJBD))
			{
				LPGPJAFCHNA.TargetPos = BDCDDLKOJBD.DIMLPEDMIBI.EKJFIIHOJHE();
				LPGPJAFCHNA.PosOffSet = LPGPJAFCHNA.TargetPos - LFAGDLCGPGH;
			}
			else
			{
				LoggerHelper.Error("没有找到车");
				LBKEJKENBKG = true;
			}
			break;
		}
		case DzCameraActionEvent.CameraFollowType.Npc:
		case DzCameraActionEvent.CameraFollowType.怪物:
		case DzCameraActionEvent.CameraFollowType.交互物:
		{
			if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(LPGPJAFCHNA.FollowId, out var PLJIMODMACH))
			{
				LPGPJAFCHNA.TargetPos = PLJIMODMACH.DIMLPEDMIBI.EKJFIIHOJHE();
				LPGPJAFCHNA.PosOffSet = LPGPJAFCHNA.TargetPos - LFAGDLCGPGH;
			}
			else
			{
				LoggerHelper.Error($"没有找到对应的id {LPGPJAFCHNA.FollowId}");
				LBKEJKENBKG = true;
			}
			break;
		}
		}
	}

	protected override void HPEMFOAJBLD()
	{
		base.HPEMFOAJBLD();
		if (!JAJKDPCKKFN)
		{
			MPIAOFKJOIP();
			ODHFDAKGPLA();
		}
		switch (LPGPJAFCHNA.CameraActionType)
		{
		case DzCameraActionEvent.CameraAction.位置变化:
			NCGMDFCIKFE();
			break;
		case DzCameraActionEvent.CameraAction.角度变化:
			OHJAJOLNHNH();
			break;
		case DzCameraActionEvent.CameraAction.跟随目标:
			NCGMDFCIKFE();
			break;
		case DzCameraActionEvent.CameraAction.视角距离变化:
		{
			CinemachineFramingTransposer mOBPOGFDAFE = AGJGCDIDOIH.PPAGDOHCAHF();
			DGCOFDNPJML(LPGPJAFCHNA, mOBPOGFDAFE);
			break;
		}
		case DzCameraActionEvent.CameraAction.解锁目标表现:
		{
			DMAIBPDOCDD.LJDOEGJAKGD.OIAAFLKKHGH(GDMIFPMBKHP.InteractiveObject, LPGPJAFCHNA.FollowId);
			if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(LPGPJAFCHNA.FollowId, out var PLJIMODMACH))
			{
				PLJIMODMACH.MOMHFPHDGEO.BHMFPGBDHBB();
			}
			LPGPJAFCHNA.UnLockAction?.Invoke();
			LBKEJKENBKG = true;
			break;
		}
		case DzCameraActionEvent.CameraAction.锁定目标表现:
			DMAIBPDOCDD.LJDOEGJAKGD.OLENJGDDCHA(GDMIFPMBKHP.InteractiveObject, LPGPJAFCHNA.FollowId);
			LBKEJKENBKG = true;
			break;
		}
	}

	private bool JFCAJCAOFON(out uint MDGKPNMCALN)
	{
		MDGKPNMCALN = 0u;
		switch (LPGPJAFCHNA.CameraEnterBattleParamType)
		{
		case DzCameraActionEvent.EnterBattleParamType.Defender:
		{
			object obj2 = INKKHPFIFHM.JOKJKBCBJAG("item1");
			if (obj2 == null)
			{
				return false;
			}
			MDGKPNMCALN = Convert.ToUInt32(obj2);
			break;
		}
		case DzCameraActionEvent.EnterBattleParamType.Attacker:
		{
			object obj = INKKHPFIFHM.JOKJKBCBJAG("item2");
			if (obj == null)
			{
				return false;
			}
			MDGKPNMCALN = Convert.ToUInt32(obj);
			break;
		}
		}
		return true;
	}
}
