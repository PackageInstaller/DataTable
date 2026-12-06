using BehaviorDesigner.Runtime;
using CommonFrameWork;
using UnityEngine;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

public class MiniShootBTHelper : global::MHBIAGNFBKD<MiniShootBTHelper>
{
	private MiniShootBTManager miniShootBtManager;

	public const string MonsterContext = "MonsterObject";

	public void InitData()
	{
		miniShootBtManager = new MiniShootBTManager();
		miniShootBtManager.OnPreLoad();
	}

	public BehaviorSource AssetToSource(BehaviorSourceAsset asset, GameObject obj)
	{
		BehaviorSource behaviorSource = new BehaviorSource(asset.bytes);
		SharedGameObject sharedGameObject = new SharedGameObject();
		SharedGameObject sharedGameObject2 = new SharedGameObject();
		GameObject dEFMPOCMDKC = Singleton<LLDABKLNGOM>.Instance.DEFMPOCMDKC;
		sharedGameObject = obj;
		sharedGameObject2 = dEFMPOCMDKC;
		behaviorSource.SetVariable("MonsterObject", sharedGameObject);
		behaviorSource.SetVariable("BehaviorTreeEffect", sharedGameObject2);
		return behaviorSource;
	}

	public BehaviorSource LoadBehaviorSource(string fileName, GameObject obj)
	{
		string path = Singleton<JIHMNDGPNMF>.Instance.LKKENKKIIDK(fileName);
		BehaviorSourceAsset asset = miniShootBtManager.LoadAsset<BehaviorSourceAsset>(path);
		return AssetToSource(asset, obj);
	}

	public void UnloadAssets()
	{
		miniShootBtManager.Release();
	}
}
