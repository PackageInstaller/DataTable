using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class BJLMJHMMGLF : Singleton<BJLMJHMMGLF>
{
	private Dictionary<string, OCNDOMDADKD> CHOFFPGEOAG = new Dictionary<string, OCNDOMDADKD>();

	public void CKJMPBMDOBD(string AIAFJJENNMK, Action<OCNDOMDADKD> KKABBKJCKKB)
	{
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<AnimationClip>(AIAFJJENNMK, FAKIKBLEAFA, KKABBKJCKKB);
	}

	public void NALMLFBHNBK(OCNDOMDADKD NHLJMOCANIE)
	{
		NHLJMOCANIE.NALMLFBHNBK();
	}

	private void FAKIKBLEAFA(string AIAFJJENNMK, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		Action<OCNDOMDADKD> action = LCHDHKPOFMB as Action<OCNDOMDADKD>;
		AnimationClip animationClip = BPNAMLNEDMJ as AnimationClip;
		if (animationClip == null)
		{
			action?.Invoke(null);
			LoggerHelper.Error("PoolSkillAnimation PreloadCallback error, assetPath = " + AIAFJJENNMK);
			return;
		}
		if (!CHOFFPGEOAG.TryGetValue(AIAFJJENNMK, out var value))
		{
			value = global::CBJBMMNFNCJ<OCNDOMDADKD>.BPNNBLKPKGL();
			value.EBKBEDDCAIG(AIAFJJENNMK, animationClip);
			CHOFFPGEOAG.Add(AIAFJJENNMK, value);
		}
		action?.Invoke(value);
	}

	public void PMBJCLINELE()
	{
		List<OCNDOMDADKD> list = global::CBJBMMNFNCJ<List<OCNDOMDADKD>>.BPNNBLKPKGL();
		foreach (KeyValuePair<string, OCNDOMDADKD> item in CHOFFPGEOAG)
		{
			OCNDOMDADKD value = item.Value;
			if (value.BAKDNICPCLE <= 0)
			{
				list.Add(value);
			}
		}
		foreach (OCNDOMDADKD item2 in list)
		{
			global::CBJBMMNFNCJ<OCNDOMDADKD>.ReleaseGlobal(item2);
			item2.GCOIBHGFMOC();
			CHOFFPGEOAG.Remove(item2.BELCOBHJFPH);
		}
		global::CBJBMMNFNCJ<List<OCNDOMDADKD>>.ReleaseGlobal(list);
	}

	protected override void AJDJGIBPJBJ()
	{
	}

	public OCNDOMDADKD KIOMHMGBHLJ(string AIAFJJENNMK)
	{
		if (CHOFFPGEOAG.TryGetValue(AIAFJJENNMK, out var value))
		{
			value.KIOMHMGBHLJ();
			return value;
		}
		value = global::CBJBMMNFNCJ<OCNDOMDADKD>.BPNNBLKPKGL();
		value.LPGHBBNLIFA(AIAFJJENNMK);
		value.KIOMHMGBHLJ();
		CHOFFPGEOAG.Add(AIAFJJENNMK, value);
		return value;
	}

	protected override void PPDFDNHBAIB()
	{
		foreach (KeyValuePair<string, OCNDOMDADKD> item in CHOFFPGEOAG)
		{
			OCNDOMDADKD value = item.Value;
			global::CBJBMMNFNCJ<OCNDOMDADKD>.ReleaseGlobal(value);
			value.GCOIBHGFMOC();
		}
		CHOFFPGEOAG.Clear();
	}
}
