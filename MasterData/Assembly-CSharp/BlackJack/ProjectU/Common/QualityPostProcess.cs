using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace BlackJack.ProjectU.Common;

public class QualityPostProcess : MonoBehaviour, IQualityInterface
{
	private PostProcessLayer _0024YyA;

	private PostProcessVolume _0024zyA;

	public PostProcessProfile mHighProfile;

	public PostProcessProfile mMiddleProfile;

	public List<PostProcessProfile> mHighProfiles;

	public List<PostProcessProfile> mMiddleProfiles;

	private int _0024ZyA;

	private bool _0024a => _0024ZyA >= 0;

	public void ChangeQuality(int p1)
	{
		switch ((QualityManager.EQuality)p1)
		{
		case QualityManager.EQuality.EHigh:
			_0024zyA.enabled = true;
			_0024zyA.profile = (_0024a ? mHighProfiles.get_Item(_0024ZyA) : mHighProfile);
			break;
		case QualityManager.EQuality.EMiddle:
			_0024zyA.enabled = true;
			_0024zyA.profile = (_0024a ? mMiddleProfiles.get_Item(_0024ZyA) : mMiddleProfile);
			break;
		case QualityManager.EQuality.ELow:
			_0024zyA.enabled = false;
			break;
		}
	}

	public void _0024kPb(int p1)
	{
		if (_0024a && !(_0024zyA == null) && _0024ZyA != p1 && p1 >= 0 && p1 < mHighProfiles.Count)
		{
			_0024ZyA = p1;
			ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
		}
	}

	public void RegisterQualityChange()
	{
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.Quality_Change, ChangeQuality);
	}

	public void RemoveQualityChange()
	{
		Singleton<EventManager>.Instance._0024zob<int>(EventID.Quality_Change, ChangeQuality);
	}

	private void _0024KPb(bool p1)
	{
		EHF ehf = _0024YyA.ehf;
		if (ehf != null)
		{
			ehf.EHFEnable = p1;
		}
	}

	public void _0024lPb()
	{
		Singleton<EventManager>.Instance._0024Wob(EventID.EHF_Change, (bool p1) =>
		{
			EHF ehf = _0024YyA.ehf;
			if (ehf != null)
			{
				ehf.EHFEnable = p1;
			}
		});
	}

	public void _0024LPb()
	{
		Singleton<EventManager>.Instance._0024zob(EventID.EHF_Change, (bool p1) =>
		{
			EHF ehf = _0024YyA.ehf;
			if (ehf != null)
			{
				ehf.EHFEnable = p1;
			}
		});
	}

	private void Awake()
	{
		_0024ZyA = -1;
		if (!mHighProfiles.IsNullOrEmpty() && !mMiddleProfiles.IsNullOrEmpty() && mHighProfiles.Count == mMiddleProfiles.Count)
		{
			_0024ZyA = 0;
		}
		_0024YyA = GetComponent<PostProcessLayer>();
		if (_0024YyA != null)
		{
			_0024lPb();
			_0024KPb(Singleton<QualityManager>.Instance.EHFEnable);
		}
		_0024zyA = GetComponentInChildren<PostProcessVolume>();
		if (_0024zyA != null)
		{
			if (mHighProfile == null)
			{
				mHighProfile = _0024zyA.profile;
			}
			if (mMiddleProfile == null)
			{
				mMiddleProfile = _0024zyA.profile;
			}
			RegisterQualityChange();
			ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
		}
	}

	private void OnDestroy()
	{
		if (_0024zyA != null)
		{
			RemoveQualityChange();
		}
		if (_0024YyA != null)
		{
			_0024LPb();
		}
	}
}
