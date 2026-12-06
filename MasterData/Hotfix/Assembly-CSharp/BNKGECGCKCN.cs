using System;
using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using UnityEngine;

[TaskCategory("新暗区")]
public class BNKGECGCKCN : DarKovEnemyBtActionBase
{
	public string DBJIFNNJBMG = "GetNextPathPos";

	protected override string PGCPEMEDFHF => "get_next_path_pos_action";

	public override KJDPLLNIBGE LNKGGAMBIDN(ENDHLKKDEPG JDNMKPCKAOB)
	{
		JKJHAPOBIDE();
		return KJDPLLNIBGE.SUCC;
	}

	public BNKGECGCKCN()
	{
	}

	public BNKGECGCKCN(IServiceProvider MBEAKNLJDEM)
	{
		FCLPJNCIBBB = MBEAKNLJDEM.GetService(typeof(NCKPFMJOBJH)) as NCKPFMJOBJH;
	}

	protected override TaskStatus JKJHAPOBIDE()
	{
		base.JKJHAPOBIDE();
		Vector3 vector = FCLPJNCIBBB.IPDNKGEFHAN().FLOFFJEJKGL.IHEHGNBKOMH();
		FCLPJNCIBBB.BKJIHCGIKJA(DBJIFNNJBMG, vector);
		return TaskStatus.Success;
	}
}
