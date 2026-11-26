using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

public class DormProcessCallPlayParam
{
	public enum EPlayCoordinateType
	{
		FollowSectionData,
		AtParamTransform
	}

	public enum ECustomDisplayMode
	{
		None,
		WhiteList,
		BlackList
	}

	public EPlayCoordinateType coordinateType;

	private Vector3 m_position;

	private Quaternion m_rotation;

	public ECustomDisplayMode customMode;

	public Dictionary<int, List<int>> customDisplayFragmentOptionDic;

	public Action redirectActionOnClickSkipBtn;

	public bool isMultipleSetHeroPosition;

	public List<EntityHandle> npcList;

	public bool isPageMaskElapse;

	public AssetOperation assetOperation;

	public bool isStoryUIEnabled = true;

	public bool isTaskStory;

	public bool ignoreCheckRepeat;

	public bool isStopOnLongReconnect;

	public Vector3 playPosition
	{
		get
		{
			return m_position;
		}
		set
		{
			m_position = value;
			coordinateType = EPlayCoordinateType.AtParamTransform;
		}
	}

	public Quaternion playRotation
	{
		get
		{
			return m_rotation;
		}
		set
		{
			m_rotation = value;
			coordinateType = EPlayCoordinateType.AtParamTransform;
		}
	}
}
