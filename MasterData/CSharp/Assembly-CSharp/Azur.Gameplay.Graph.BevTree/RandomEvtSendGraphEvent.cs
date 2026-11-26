using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("随机事件-发送消息给蓝图", 0)]
[Description("发送消息")]
public class RandomEvtSendGraphEvent : CommonOneBaseAction
{
	[BlackboardOnly]
	[Name("接收消息的蓝图id", 0)]
	public BBParameter<int> blueprintId;

	[BlackboardOnly]
	public BBParameter<int> senderWorldMapId;

	[BlackboardOnly]
	public BBParameter<int> intValue;

	public bool intUseEntityPrefix;

	[BlackboardOnly]
	public BBParameter<string> strValue;

	public bool strUseEntityPrefix;

	[BlackboardOnly]
	public BBParameter<Vector3> v3Value;

	[BlackboardOnly]
	public BBParameter<int> intListValue;

	public bool v3UseEntityPrefix;

	protected override bool OnPlay()
	{
		RandomEvtGraphArgs randomEvtGraphArgs = ClassManager.Get<RandomEvtGraphArgs>();
		if (blueprintId != null)
		{
			randomEvtGraphArgs.InitBlueprint(blueprintId.value);
		}
		VarList varList = VarList.Get();
		varList.AddInt(0);
		varList.AddObject(null);
		varList.AddObject(randomEvtGraphArgs);
		AddBlackBoardValues(varList);
		EventAdapter<EGraphEvent>.instance.Dispatch(EGraphEvent.OnRandomEvtSendToBlueprintEvt, varList);
		ClassManager.Free(randomEvtGraphArgs);
		return true;
	}

	protected virtual void AddBlackBoardValues(VarList args)
	{
		int blackBoardValue = GraphHelper.GetBlackBoardValue<int>(blackboard, "entityIndex");
		if (intValue != null && !string.IsNullOrEmpty(intValue.name))
		{
			string key = (intUseEntityPrefix ? (intValue.name + blackBoardValue) : intValue.name);
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			dictionary.set_Item(key, intValue.value);
			args.AddObject(dictionary);
		}
		else
		{
			args.AddObject(null);
		}
		args.AddObject(null);
		if (strValue != null && !string.IsNullOrEmpty(strValue.name))
		{
			string key = (strUseEntityPrefix ? (strValue.name + blackBoardValue) : strValue.name);
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			dictionary2.set_Item(key, strValue.value);
			args.AddObject(dictionary2);
		}
		else
		{
			args.AddObject(null);
		}
		if (v3Value != null && !string.IsNullOrEmpty(v3Value.name))
		{
			string key = (v3UseEntityPrefix ? (v3Value.name + blackBoardValue) : v3Value.name);
			Dictionary<string, Vector3> dictionary3 = new Dictionary<string, Vector3>();
			dictionary3.set_Item(key, v3Value.value);
			args.AddObject(dictionary3);
		}
		else
		{
			args.AddObject(null);
		}
		if (intListValue != null && !string.IsNullOrEmpty(intListValue.name))
		{
			Dictionary<string, int> dictionary4 = new Dictionary<string, int>();
			dictionary4.set_Item(intListValue.name, intListValue.value);
			args.AddObject(dictionary4);
		}
		else
		{
			args.AddObject(null);
		}
	}
}
