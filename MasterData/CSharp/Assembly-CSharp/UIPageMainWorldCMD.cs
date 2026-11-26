using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Units.World;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using YooAsset;

public class UIPageMainWorldCMD : MonoBehaviour
{
	public LInputField inputCMD;

	public LButton btnOK;

	private List<int> NPCID;

	private void Awake()
	{
		btnOK.onClick.AddListener(OnBtnOKClick);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnBtnOKClick()
	{
		string[] array = inputCMD.text.Split(' ');
		switch (array[0])
		{
		case "TestLockPersistentManager":
			break;
		case "TestHandle":
			break;
		case "Log":
			_ = array[1];
			break;
		case "Load":
		{
			string input = array[1];
			bool isAsync = array.Length > 2 && array[2] != "0";
			float.TryParse(array[2], out var result);
			CMDLoad_TestGLoadAsset(input, isAsync, result).Forget();
			break;
		}
		case "FreeMonsterEntity":
		{
			int configid = int.Parse(array[1]);
			float delay = float.Parse(array[2]);
			CMDFreeMonsterEntity(configid, delay).Forget();
			break;
		}
		case "TestModelCancle":
			CMDTestModelCancle().Forget();
			break;
		case "TestEntityActive":
			CMDTestEntityActive().Forget();
			break;
		case "NPC":
		{
			Vector3 position = EntityManager.ControllingHeroEntity.entity.data.GetPosition();
			int spawnerId = int.Parse(array[1]);
			WorldInstanceCreationData creationData = default;
			Vector3 vector = Random.insideUnitSphere * (Random.value * 7f + 3f);
			vector.y = 0f;
			Vector3 vector2 = position + vector;
			Quaternion rot = Quaternion.LookRotation((position - vector2).normalized, Vector3.up);
			creationData.spawnerId = spawnerId;
			creationData.pos = vector2;
			creationData.rot = rot;
			creationData.scale = Vector3.one;
			int item = EntityManager.CreateWorldEntity(creationData, LoadPriority.High);
			if (NPCID == null)
			{
				NPCID = new List<int>();
			}
			NPCID.Add(item);
			break;
		}
		case "DestroyNPC":
		{
			foreach (int item2 in NPCID)
			{
				EntityManager.RemoveEntityWithEntityId(item2);
			}
			break;
		}
		case "TestBool":
		{
			EffectControl.FitCollisionMode fitCollisionMode = EffectControl.FitCollisionMode.None;
			float realtimeSinceStartup2 = Time.realtimeSinceStartup;
			Debug.LogError($"start time = {Time.realtimeSinceStartup}");
			for (int i = 0; i < 100000; i++)
			{
			}
			Debug.LogError($"use time = {Time.realtimeSinceStartup - realtimeSinceStartup2}");
			break;
		}
		case "LoadElement":
		{
			int num3 = int.Parse(array[1]);
			string address = $"Config/Battle/Element/Assets/ast_{num3}.asset";
			_ = Time.realtimeSinceStartup;
			AssetManager.Instance.LoadAssetSync<TElementParams>(address, EAssetOperationModule.Battle).GetAsset<TElementParams>();
			break;
		}
		case "LoadElementAll":
			SkillConfigManager.PreloadAllElement();
			break;
		case "BlockMainThread":
		{
			float num = float.Parse(array[1]);
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			int num2 = 0;
			while (Time.realtimeSinceStartup < realtimeSinceStartup + num)
			{
				num2++;
			}
			break;
		}
		}
	}

	private async UniTaskVoid CMDLoad_TestGLoadAsset(string _input, bool _isAsync, float _interval = 0f)
	{
		bool oldEnabled = ProfilerTool.m_enable;
		if (!oldEnabled)
		{
			ProfilerTool.Open();
		}
		List<string> vPath = new List<string>();
		if (!string.IsNullOrEmpty(_input))
		{
			string[] array = _input.Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					string item = array[i].Trim();
					vPath.Add(item);
				}
			}
		}
		float timeAll = Time.realtimeSinceStartup;
		ReferenceCallback refCall = ClassManager.Get<ReferenceCallback>();
		refCall.AddRef();
		for (int j = 0; j < vPath.Count; j++)
		{
			string text = vPath.get_Item(j);
			string str = "TestGLoadAssetOne[" + text + "]";
			using (new ProfilerScopeName(str))
			{
				refCall.AddRef();
				_ = Time.realtimeSinceStartup;
				AzurAssets.LoadAsset<Object>(text, _isAsync).Completed += (AssetHandle assetHandle) =>
				{
					refCall.DecRef();
					_ = assetHandle.AssetObject != null;
				};
			}
			if (_interval > 0f)
			{
				await UniTask.WaitForSeconds(_interval);
			}
		}
		refCall.onCallback = () =>
		{
			Debug.LogError($"allTime:{Time.realtimeSinceStartup - timeAll}");
		};
		refCall.DecRef();
		if (!oldEnabled)
		{
			ProfilerTool.Close();
		}
	}

	private async UniTaskVoid CMDFreeMonsterEntity(int configid, float delay)
	{
		await UniTask.WaitForSeconds(delay);
	}

	private async UniTaskVoid CMDTestModelCancle()
	{
		await UniTask.WaitForSeconds(1);
		string path = "Character/Prefab/pre_1_04_101003.prefab";
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		CancellationToken token = cancellationTokenSource.Token;
		bool storeSuc = false;
		ModelManager.StoreOne(EntityManager.ControllingEntity, path.GetHashCode(), 1, path, () =>
		{
			storeSuc = true;
		}, token);
		if (!storeSuc)
		{
			await UniTask.WaitUntil(() => storeSuc, PlayerLoopTiming.Update, token);
		}
		IModel m_Model = await ModelManager.Get(path.GetHashCode(), null, Vector3.zero, Quaternion.identity, autoActive: true, token);
		if (m_Model == null)
		{
			Debug.LogError("未加载到模型 " + path);
			return;
		}
		await UniTask.WaitForSeconds(2, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		ModelManager.Free(m_Model);
	}

	private async UniTaskVoid CMDTestEntityActive()
	{
		await UniTask.WaitForSeconds(1);
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity != null)
		{
			entity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			await UniTask.WaitForSeconds(3);
			entity.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.Formation);
		}
	}
}
