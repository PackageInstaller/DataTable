using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public static class FFDJIEBKKFN
{
	public static GameObject EACNKANKJHI(IList<string> CDHKHELIMIL, bool PJPIKNJBDFN)
	{
		if (CDHKHELIMIL == null || CDHKHELIMIL.Count == 0)
		{
			return null;
		}
		GameObject gameObject = null;
		foreach (string item in CDHKHELIMIL)
		{
			string[] array = item.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			if (array.Length != 2)
			{
				if (PJPIKNJBDFN)
				{
					throw new Exception("[Tutorial] [策划Bug] click_area_position字段 解析错误");
				}
				return null;
			}
			string text = array[0];
			int num = int.Parse(array[1]);
			text = text.Replace("[Platform]", GameRoot.Instance.AdapterPlatform.ToString());
			gameObject = (gameObject ? gameObject : Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.gameObject);
			Transform transform = gameObject.transform.Find(text);
			if (transform == null)
			{
				if (PJPIKNJBDFN)
				{
					throw new Exception("[Tutorial] [策划Bug] 目标UI未找到 请检查click_area_position字段");
				}
				return null;
			}
			if (num == 0)
			{
				gameObject = transform.gameObject;
				continue;
			}
			int num2 = num - 1;
			if (num2 > transform.childCount - 1)
			{
				if (PJPIKNJBDFN)
				{
					throw new Exception("[Tutorial] [策划Bug] 子物体查找索引越界 请检查click_area_position字段冒号后面的数字");
				}
				return null;
			}
			gameObject = transform.GetChild(num2).gameObject;
		}
		return gameObject;
	}

	public static bool FBAACGLAFNB(NKLPIPAEHCL CPCGADACFKL, int NEJIDECLNML)
	{
		if (!Singleton<POIKMNKBCAF>.Instance.POHHGJNEIFP)
		{
			return false;
		}
		if (CPCGADACFKL == null)
		{
			return false;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>(NEJIDECLNML, KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>(NEJIDECLNML);
		if (mCCHHLJGDBF == null)
		{
			return false;
		}
		if (!string.IsNullOrWhiteSpace(CPCGADACFKL.AHIABEJBMFA))
		{
			return mCCHHLJGDBF.MLLNNPOCEDM.name.Contains(CPCGADACFKL.AHIABEJBMFA);
		}
		if (CPCGADACFKL.KNDPEKIAGEO != null)
		{
			foreach (KeyValuePair<string, int> item in CPCGADACFKL.KNDPEKIAGEO)
			{
				if (item.Key.Contains(mCCHHLJGDBF.MLLNNPOCEDM.name))
				{
					return true;
				}
			}
			return false;
		}
		if (CPCGADACFKL.BKANHANNJLH != null && CPCGADACFKL.BKANHANNJLH.Count > 0)
		{
			foreach (string item2 in CPCGADACFKL.BKANHANNJLH)
			{
				if (item2.Contains(mCCHHLJGDBF.MLLNNPOCEDM.name))
				{
					return true;
				}
			}
			return false;
		}
		if (CPCGADACFKL.DELEFPEPFFN != null && CPCGADACFKL.DELEFPEPFFN.Count > 0)
		{
			foreach (KeyValuePair<string, string> item3 in CPCGADACFKL.DELEFPEPFFN)
			{
				if (item3.Key.Contains(mCCHHLJGDBF.MLLNNPOCEDM.name))
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}
}
