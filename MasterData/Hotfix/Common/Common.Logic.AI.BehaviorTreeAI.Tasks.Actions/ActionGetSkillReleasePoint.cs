using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;
using GF2.FixedMath;
using UnityEngine;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class ActionGetSkillReleasePoint : FilterAction
{
	public SharedSkillID SkillId;

	public SharedListOfGrid InputGirdList;

	public SharedListOfGrid OutputGirdList;

	private List<NCNLJOAEJGK> Result = new List<NCNLJOAEJGK>(8);

	public override TaskStatus OnUpdate()
	{
		KPMGCBPIFBH battleOwner = m_BattleOwner;
		if (SkillId.IsNone || OutputGirdList.IsNone || battleOwner == null)
		{
			return TaskStatus.Failure;
		}
		OutputGirdList.Value.Clear();
		if (!InputGirdList.IsNone && InputGirdList.Value.Count > 1)
		{
			NKPCJIMOOLG.HCACLDKOOCC("ActionGetSkillReleasePoint InputGirdList.Count can't be greater than 1");
			return TaskStatus.Failure;
		}
		NCNLJOAEJGK nCNLJOAEJGK = battleOwner.BHHDFGNPJGE;
		fix64 fix65 = fix64.MEKONCAOKFG(0);
		if (!InputGirdList.IsNone && InputGirdList.Value.Count > 0)
		{
			nCNLJOAEJGK = m_GridMap.EFNOKNLJFLE(InputGirdList.Value.get_Item(0));
			fix65 = fix64.MEKONCAOKFG(GLOHNDDICHG.JMMDHFCPKEK(Vector3.forward, nCNLJOAEJGK.FIKBKOKEOIB - battleOwner.BHHDFGNPJGE.FIKBKOKEOIB));
		}
		else
		{
			fix65 = fix64.MEKONCAOKFG(GLOHNDDICHG.JMMDHFCPKEK(Vector3.forward, battleOwner.NLNIOFKGBOH));
		}
		CGDNCFOLPIG cGDNCFOLPIG = null;
		if (battleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB))
		{
			cGDNCFOLPIG = AAKDAINNPBB.KDDGBCHFDKJ(SkillId.Value);
		}
		if (cGDNCFOLPIG == null || !cGDNCFOLPIG.ECEIJDOKKNF())
		{
			return TaskStatus.Failure;
		}
		BattleBtUtils.GetGridsInSkillRangeAndInBound(mBattleField, cGDNCFOLPIG, nCNLJOAEJGK, fix65, ref Result, (int)battleOwner.AENAHKGIEBP, ignoreLayer: false);
		OutputGirdList.Value.Capacity = Math.Max(Result.Count, OutputGirdList.Value.Capacity);
		NCNLJOAEJGK kBDLEIHBHMF = battleOwner.BHHDFGNPJGE;
		LFMHEIEKGGG lFMHEIEKGGG = mBattleField.GCHKIALMBPP;
		bool flag = cGDNCFOLPIG.OHJJNCNJCCN.IMOIABNBOED;
		foreach (NCNLJOAEJGK item in Result)
		{
			long num = 0L;
			if (flag)
			{
				if (lFMHEIEKGGG.MFLECJCIEJM(item.GPNEDNDNELJ) || item.GPNEDNDNELJ == nCNLJOAEJGK.GPNEDNDNELJ)
				{
					continue;
				}
			}
			else
			{
				num = lFMHEIEKGGG.HIHGMJKGBID(item.GPNEDNDNELJ);
			}
			KPMGCBPIFBH iEELGIJIDAL = ((num == 0L) ? null : mBattleField.IDHPIPJFOED.DNBBMBFIJIP(Unique.MEKONCAOKFG(num)));
			if (cGDNCFOLPIG.NPIDAGJAJMK(m_Context, iEELGIJIDAL, item, nCNLJOAEJGK, kBDLEIHBHMF))
			{
				OutputGirdList.Value.Add(item.GPNEDNDNELJ);
			}
		}
		Result.Clear();
		if (OutputGirdList.Value.Count <= 0)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}
}
