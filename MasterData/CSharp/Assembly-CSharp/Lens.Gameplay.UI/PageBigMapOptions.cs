using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class PageBigMapOptions : UIOptions
{
	public struct SpecialParams
	{
		public int map_id;

		public int obj_id;

		public int special_type;

		public Vector3 pos;
	}

	public int areaId;

	public string ani;

	public int birthPoint;

	public string exitName;

	public WorldConst.EPagBigMapOpenMode? openModule;

	public string unlockParam;

	public List<string> jumpParams;

	public Vector3 areaPos = Vector3.zero;

	public int taskId;

	public List<int[]> targetParam;

	public SpecialParams specialParams;

	public bool hasHomeTrace;

	public bool showMythical;

	public MapNodeBase trackNode;

	public Action openCallback;

	public override void OnReset()
	{
		base.OnReset();
		areaId = 0;
		ani = null;
		birthPoint = 0;
		exitName = null;
		openModule = null;
		unlockParam = null;
		jumpParams = null;
		areaPos = Vector3.zero;
		taskId = 0;
		targetParam = null;
		specialParams = default;
		hasHomeTrace = false;
		showMythical = false;
		trackNode = null;
		openCallback = null;
	}
}
