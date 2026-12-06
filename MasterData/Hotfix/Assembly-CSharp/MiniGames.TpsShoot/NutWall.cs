using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace MiniGames.TpsShoot;

public class NutWall : StructureBase
{
	public BoxCollider collider;

	public GameObject _hitEff;

	public GameObject _passEff;

	private HashSet<uint> KLNAFBLLAKG = new HashSet<uint>();

	public override void LPGHBBNLIFA()
	{
		collider = GetComponent<BoxCollider>();
		hp = (int)MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curMissionData.DKOKBILGPBH;
		brokenHp = hp / 2;
		KLNAFBLLAKG.Clear();
		base.LPGHBBNLIFA();
	}

	public override void PFNMINLLJFD(int MFCHHHIPJBP, Character NDAJIJLLPDN)
	{
		if (hp > 0)
		{
			base.PFNMINLLJFD(MFCHHHIPJBP, NDAJIJLLPDN);
			_hitEff.KJKHOEOBEPE(JLDANEKNAAH: false);
			_hitEff.KJKHOEOBEPE(JLDANEKNAAH: true);
			MILOOLGACKD mILOOLGACKD = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.AICJAMPBKNG(FJFPLIBNPEL.NutShieldDamage);
			if (shield > 0 && NDAJIJLLPDN is Enemy enemy && mILOOLGACKD != null)
			{
				enemy.BEOJMBBFPAO(null, (int)((float)(MFCHHHIPJBP * mILOOLGACKD.EAPDALGAFOH.BLBAOLKJKLI[0]) / 100f), null, enemy.transform.position, JHAPPHGCCFJ: false, JIBHGPEMHLB.Real);
			}
		}
	}

	public bool GEBMFPHEPAG(Enemy ILCDDLDDHCM)
	{
		if (BHNDPDHFOFL == HKJAONABHHM.DISAPPEAR)
		{
			return false;
		}
		Collider[] componentsInChildren = ILCDDLDDHCM.transform.GetComponentsInChildren<Collider>();
		foreach (Collider collider in componentsInChildren)
		{
			if (!this.collider.bounds.Intersects(collider.bounds))
			{
				continue;
			}
			if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.AICJAMPBKNG(FJFPLIBNPEL.NutWallExpire) != null)
			{
				if (!KLNAFBLLAKG.Contains(ILCDDLDDHCM.guid))
				{
					KLNAFBLLAKG.Add(ILCDDLDDHCM.guid);
					_passEff.KJKHOEOBEPE(JLDANEKNAAH: false);
					_passEff.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
				return false;
			}
			return true;
		}
		return false;
	}
}
