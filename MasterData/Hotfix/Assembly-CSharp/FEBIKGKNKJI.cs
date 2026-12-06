using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LightningBolt;
using MiniGames.Motorcycle;
using UnityEngine;

public class FEBIKGKNKJI : HCEGKLFLLOC
{
	private int PLDMCHLBBHH;

	private uint PMIOKCBIBFC;

	private Dictionary<Enemy, List<LightningBoltScript>> GINJJLLGGAB = new Dictionary<Enemy, List<LightningBoltScript>>();

	private EffectFx OBKPGHELJPI;

	[CompilerGenerated]
	private float OILCOEBMLKE(Enemy LMOJOLOLOCJ)
	{
		return Vector3.Distance(LMOJOLOLOCJ.transform.position, KNKKOKLLMCC.transform.position);
	}

	public override void FBAOCFNNCNI()
	{
		base.FBAOCFNNCNI();
		OCHPJOOGPJG.KNKKOKLLMCC.isParalyze = false;
		GINJJLLGGAB.Clear();
		if (OBKPGHELJPI != null)
		{
			OBKPGHELJPI.NALMLFBHNBK();
			OBKPGHELJPI = null;
		}
	}

	[CompilerGenerated]
	private bool JCCDJHOAOBC(Enemy LMOJOLOLOCJ)
	{
		if (LMOJOLOLOCJ != KNKKOKLLMCC)
		{
			return !LMOJOLOLOCJ.isDie;
		}
		return false;
	}

	public override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		BABKHNIDEKA();
	}

	public override void BABKHNIDEKA()
	{
		base.BABKHNIDEKA();
		OCHPJOOGPJG.KNKKOKLLMCC.isParalyze = true;
		GINJJLLGGAB.Clear();
		if (PLDMCHLBBHH <= 0 || PMIOKCBIBFC == 0)
		{
			return;
		}
		List<Enemy> list = ABKPOCKOIPH(PLDMCHLBBHH);
		if (list == null)
		{
			return;
		}
		foreach (Enemy item in list)
		{
			item.AMLNMHGGPGJ(PMIOKCBIBFC);
			string aIAFJJENNMK = "Assets/ArtsResource/Effect/Effect_activity/Motorcycle/Moto_prefab/Effect_Debuff_Line_Elec.prefab";
			OBKPGHELJPI = Singleton<DPONOAHHMCK>.Instance.IFNOGMCLLNE(aIAFJJENNMK);
			LightningBoltScript[] componentsInChildren = OBKPGHELJPI.GetComponentsInChildren<LightningBoltScript>();
			if (componentsInChildren != null)
			{
				if (!GINJJLLGGAB.ContainsKey(item))
				{
					GINJJLLGGAB.Add(item, new List<LightningBoltScript>());
				}
				GINJJLLGGAB.get_Item(item).AddRange(componentsInChildren);
				LightningBoltScript[] array = componentsInChildren;
				foreach (LightningBoltScript obj in array)
				{
					obj.StartPosition = KNKKOKLLMCC.transform.position;
					obj.EndPosition = item.transform.position;
				}
			}
			OBKPGHELJPI.LEEGGLBECPL(0.5f);
		}
	}

	public override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		foreach (KeyValuePair<Enemy, List<LightningBoltScript>> item in GINJJLLGGAB)
		{
			foreach (LightningBoltScript item2 in item.Value)
			{
				item2.StartPosition = KNKKOKLLMCC.transform.position;
				item2.EndPosition = item.Key.transform.position;
			}
		}
	}

	public override void FAGHHFMMNLH(IJEDOJPGJBD OCHPJOOGPJG)
	{
	}

	private List<Enemy> ABKPOCKOIPH(int INBEPFFJIJG)
	{
		List<Enemy> list = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.enemySpawner.EAKAAHHILCO();
		if (list == null)
		{
			return null;
		}
		list = (from LMOJOLOLOCJ in list
			where LMOJOLOLOCJ != KNKKOKLLMCC && !LMOJOLOLOCJ.isDie
			orderby Vector3.Distance(LMOJOLOLOCJ.transform.position, KNKKOKLLMCC.transform.position)
			select LMOJOLOLOCJ).ToList();
		int count = Math.Min(INBEPFFJIJG, list.Count);
		return list.GetRange(0, count);
	}
}
