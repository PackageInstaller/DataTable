using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using MiniGames.Motorcycle;
using UnityEngine;

public class OEANDMIEFIF : HCEGKLFLLOC
{
	private float FMDDONDECMJ;

	private float FHODOJOFOEB;

	private uint LOKMLJIFKIO;

	private float BILAIJGNGMJ;

	private EffectFx OBKPGHELJPI;

	public override void BABKHNIDEKA()
	{
	}

	public override void FBAOCFNNCNI()
	{
		base.FBAOCFNNCNI();
		if (OBKPGHELJPI != null)
		{
			OBKPGHELJPI.NALMLFBHNBK();
			OBKPGHELJPI = null;
		}
	}

	public override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (!(MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - BILAIJGNGMJ >= FHODOJOFOEB))
		{
			return;
		}
		BILAIJGNGMJ = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
		List<Enemy> list = FCFMJEMFAON();
		if (list == null)
		{
			return;
		}
		foreach (Enemy item in list)
		{
			item.BEOJMBBFPAO(KNKKOKLLMCC, LOKMLJIFKIO);
		}
	}

	private List<Enemy> FCFMJEMFAON()
	{
		return MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.enemySpawner.EAKAAHHILCO()?.Where((Enemy LMOJOLOLOCJ) => LMOJOLOLOCJ != KNKKOKLLMCC && !LMOJOLOLOCJ.isDie && Vector3.Distance(LMOJOLOLOCJ.transform.position, KNKKOKLLMCC.transform.position) <= FMDDONDECMJ).ToList();
	}

	public override void FAGHHFMMNLH(IJEDOJPGJBD OCHPJOOGPJG)
	{
	}

	public override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
	}

	[CompilerGenerated]
	private bool MLODCKNHAMB(Enemy LMOJOLOLOCJ)
	{
		if (LMOJOLOLOCJ != KNKKOKLLMCC && !LMOJOLOLOCJ.isDie)
		{
			return Vector3.Distance(LMOJOLOLOCJ.transform.position, KNKKOKLLMCC.transform.position) <= FMDDONDECMJ;
		}
		return false;
	}
}
