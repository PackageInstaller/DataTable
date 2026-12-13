using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace BlackJack.ProjectU.Common;

public class QualityPostProcess : MonoBehaviour, IQualityInterface
{
	private PostProcessLayer _0024byA;

	private PostProcessVolume _0024ByA;

	public PostProcessProfile mHighProfile;

	public PostProcessProfile mMiddleProfile;

	public List<PostProcessProfile> mHighProfiles;

	public List<PostProcessProfile> mMiddleProfiles;

	private int _0024cyA;

	private bool _0024a => _0024cyA >= 0;

	public void ChangeQuality(int _1)
	{
		switch ((QualityManager.EQuality)_1)
		{
		case QualityManager.EQuality.EHigh:
			_0024ByA.enabled = true;
			_0024ByA.profile = (_0024a ? mHighProfiles.get_Item(_0024cyA) : mHighProfile);
			break;
		case QualityManager.EQuality.EMiddle:
			_0024ByA.enabled = true;
			_0024ByA.profile = (_0024a ? mMiddleProfiles.get_Item(_0024cyA) : mMiddleProfile);
			break;
		case QualityManager.EQuality.ELow:
			_0024ByA.enabled = false;
			break;
		}
	}

	public void _0024Cpb(int _1)
	{
		if (_0024a && !(_0024ByA == null) && _0024cyA != _1 && _1 >= 0 && _1 < mHighProfiles.Count)
		{
			_0024cyA = _1;
			ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
		}
	}

	public void RegisterQualityChange()
	{
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.Quality_Change, ChangeQuality);
	}

	public void RemoveQualityChange()
	{
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.Quality_Change, ChangeQuality);
	}

	private void _0024dpb(bool _1)
	{
		EHF ehf = _0024byA.ehf;
		if (ehf != null)
		{
			ehf.EHFEnable = _1;
		}
	}

	public void _0024Dpb()
	{
		Singleton<EventManager>.Instance._0024QNb(EventID.EHF_Change, (bool eHFEnable) =>
		{
			EHF ehf = _0024byA.ehf;
			if (ehf != null)
			{
				ehf.EHFEnable = eHFEnable;
			}
		});
	}

	public void _0024epb()
	{
		Singleton<EventManager>.Instance._0024tNb(EventID.EHF_Change, (bool eHFEnable) =>
		{
			EHF ehf = _0024byA.ehf;
			if (ehf != null)
			{
				ehf.EHFEnable = eHFEnable;
			}
		});
	}

	private void Awake()
	{
		_0024cyA = -1;
		if (!mHighProfiles.IsNullOrEmpty() && !mMiddleProfiles.IsNullOrEmpty() && mHighProfiles.Count == mMiddleProfiles.Count)
		{
			_0024cyA = 0;
		}
		_0024byA = GetComponent<PostProcessLayer>();
		if (_0024byA != null)
		{
			_0024Dpb();
			_0024dpb(Singleton<QualityManager>.Instance.EHFEnable);
		}
		_0024ByA = GetComponentInChildren<PostProcessVolume>();
		if (_0024ByA != null)
		{
			if (mHighProfile == null)
			{
				mHighProfile = _0024ByA.profile;
			}
			if (mMiddleProfile == null)
			{
				mMiddleProfile = _0024ByA.profile;
			}
			RegisterQualityChange();
			ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
		}
	}

	private void OnDestroy()
	{
		if (_0024ByA != null)
		{
			RemoveQualityChange();
		}
		if (_0024byA != null)
		{
			_0024epb();
		}
	}
}
