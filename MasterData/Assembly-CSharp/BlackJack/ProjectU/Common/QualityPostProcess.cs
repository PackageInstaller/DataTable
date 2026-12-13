using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace BlackJack.ProjectU.Common;

public class QualityPostProcess : MonoBehaviour, IQualityInterface
{
	private PostProcessLayer _0024kwA;

	private PostProcessVolume _0024KwA;

	public PostProcessProfile mHighProfile;

	public PostProcessProfile mMiddleProfile;

	public List<PostProcessProfile> mHighProfiles;

	public List<PostProcessProfile> mMiddleProfiles;

	private int _0024lwA;

	private bool _0024a => _0024lwA >= 0;

	public void ChangeQuality(int _1)
	{
		switch ((QualityManager.EQuality)_1)
		{
		case QualityManager.EQuality.EHigh:
			_0024KwA.enabled = true;
			_0024KwA.profile = (_0024a ? mHighProfiles.get_Item(_0024lwA) : mHighProfile);
			break;
		case QualityManager.EQuality.EMiddle:
			_0024KwA.enabled = true;
			_0024KwA.profile = (_0024a ? mMiddleProfiles.get_Item(_0024lwA) : mMiddleProfile);
			break;
		case QualityManager.EQuality.ELow:
			_0024KwA.enabled = false;
			break;
		}
	}

	public void _0024zOb(int _1)
	{
		if (_0024a && !(_0024KwA == null) && _0024lwA != _1 && _1 >= 0 && _1 < mHighProfiles.Count)
		{
			_0024lwA = _1;
			ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
		}
	}

	public void RegisterQualityChange()
	{
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.Quality_Change, ChangeQuality);
	}

	public void RemoveQualityChange()
	{
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.Quality_Change, ChangeQuality);
	}

	private void _0024ZOb(bool _1)
	{
		EHF ehf = _0024kwA.ehf;
		if (ehf != null)
		{
			ehf.EHFEnable = _1;
		}
	}

	public void _0024apb()
	{
		Singleton<EventManager>.Instance._0024nNb(EventID.EHF_Change, (bool eHFEnable) =>
		{
			EHF ehf = _0024kwA.ehf;
			if (ehf != null)
			{
				ehf.EHFEnable = eHFEnable;
			}
		});
	}

	public void _0024Apb()
	{
		Singleton<EventManager>.Instance._0024PNb(EventID.EHF_Change, (bool eHFEnable) =>
		{
			EHF ehf = _0024kwA.ehf;
			if (ehf != null)
			{
				ehf.EHFEnable = eHFEnable;
			}
		});
	}

	private void Awake()
	{
		_0024lwA = -1;
		if (!mHighProfiles.IsNullOrEmpty() && !mMiddleProfiles.IsNullOrEmpty() && mHighProfiles.Count == mMiddleProfiles.Count)
		{
			_0024lwA = 0;
		}
		_0024kwA = GetComponent<PostProcessLayer>();
		if (_0024kwA != null)
		{
			_0024apb();
			_0024ZOb(Singleton<QualityManager>.Instance.EHFEnable);
		}
		_0024KwA = GetComponentInChildren<PostProcessVolume>();
		if (_0024KwA != null)
		{
			if (mHighProfile == null)
			{
				mHighProfile = _0024KwA.profile;
			}
			if (mMiddleProfile == null)
			{
				mMiddleProfile = _0024KwA.profile;
			}
			RegisterQualityChange();
			ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
		}
	}

	private void OnDestroy()
	{
		if (_0024KwA != null)
		{
			RemoveQualityChange();
		}
		if (_0024kwA != null)
		{
			_0024Apb();
		}
	}
}
