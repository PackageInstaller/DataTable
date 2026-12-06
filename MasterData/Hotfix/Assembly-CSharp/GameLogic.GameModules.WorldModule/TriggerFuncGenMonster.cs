using Framework.Helper;
using Framework.Resource;
using GameLogic.GameModules.CharacterModule;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncGenMonster : TriggerFunc
{
	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		WorldMarkerArray currentWorldMarkerArray = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray;
		int num = _param.GetInt(0);
		GroupMember[] array = new GroupMember[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = new GroupMember
			{
				CharacterID = _param.GetInt(i + 1),
				DelayTime = _param.GetFloat(i)
			};
			WorldMarker worldMarker = currentWorldMarkerArray[_param.GetString(i + 1)];
			if (worldMarker == null)
			{
				Debug.LogError("missing marker: " + _param.GetString(i + 1));
			}
			array[i].MarkerPos = worldMarker.CachedTrans.position;
			array[i].MarkerRot = worldMarker.CachedTrans.rotation;
		}
		Camp camp = (Camp)_param.GetInt(num + 1);
		camp = ((camp == Camp.Void) ? Camp.Blue : camp);
		CharacterGroup.Create(_param.GetString(0), camp, array, CharacterTag.Zero, null);
		AssetPath assetPath = _param.GetAssetPath(0);
		if (!string.IsNullOrEmpty(assetPath))
		{
			MonoSingleton<EffectMgr>.Get().PlayEffect(assetPath, null);
		}
		return true;
	}

	public override void CharacterExit(Character character, Collider other)
	{
	}

	public override void ColliderEnter(Collider other)
	{
	}

	public override void ColliderExit(Collider other)
	{
	}
}
