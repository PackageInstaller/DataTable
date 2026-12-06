using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditGridArtItem : HotBehaviour
{
	public Text tipsSize;

	public Text tipsId;

	private BattleEditGridArtData _data;

	private OnSelectGridArtItem _cbSelect;

	private GameObject _itemGo;

	public BattleEditGridArtData data
	{
		[CompilerGenerated]
		get
		{
			return _data;
		}
	}

	public GameObject itemGo
	{
		[CompilerGenerated]
		get
		{
			return _itemGo;
		}
	}

	public static BattleEditGridArtItem Show(BattleEditGridArtType type, Transform parent, BattleEditGridArtData data, OnSelectGridArtItem cbSelect)
	{
		BattleEditGridArtItem battleEditGridArtItem = LogicUtils.AddChild<BattleEditGridArtItem>(parent, "UIPrefabsScenes/BattleEditScene/BattleEditGridArtItem", -1, string.Empty);
		battleEditGridArtItem.Init(type, data, cbSelect);
		return battleEditGridArtItem;
	}

	private void Init(BattleEditGridArtType type, BattleEditGridArtData data, OnSelectGridArtItem cbSelect)
	{
		_data = data;
		_cbSelect = cbSelect;
		tipsId.text = data.title;
		string path = data.path;
		if (path == string.Empty)
		{
			_data.size.x = 1;
			_data.size.y = 1;
			_itemGo = null;
			tipsSize.text = "1X1";
		}
		else
		{
			GameObject gameObject = WMResources.Load<GameObject>(path);
			if (gameObject == null)
			{
				Debug.LogError("没有找到此预置：" + path);
				tipsSize.text = "error";
				return;
			}
			GameObject gameObject2 = Object.Instantiate(gameObject);
			gameObject2.layer = LayerDefine.LayerUI;
			gameObject2.transform.SetParent(transform);
			Common.ChangeLayer(gameObject2.transform, LayerDefine.LayerUI);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.Euler(new Vector3(-90f, 0f, 0f));
			gameObject2.transform.localScale = gameObject.transform.localScale;
			if (type == BattleEditGridArtType.Card)
			{
				AdapterRotateByCamera(gameObject2, 90f);
				SkeletonMecanim componentInChildren = gameObject2.GetComponentInChildren<SkeletonMecanim>();
				SkeletonUtility[] componentsInChildren = gameObject2.GetComponentsInChildren<SkeletonUtility>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					HotBehaviour.DestroyImmediate(componentsInChildren[i]);
				}
				SkeletonDataAsset skeletonDataAsset = componentInChildren.SkeletonDataAsset;
				GameObject gameObject3 = componentInChildren.gameObject;
				HotBehaviour.DestroyImmediate(componentInChildren);
				SkeletonAnimation skeletonAnimation = gameObject3.AddComponent<SkeletonAnimation>();
				skeletonAnimation.loop = true;
				skeletonAnimation.skeletonDataAsset = skeletonDataAsset;
				skeletonAnimation.Initialize(overwrite: true);
				try
				{
					skeletonAnimation.AnimationName = "idle";
				}
				catch
				{
				}
			}
			ParticleSystem[] componentsInChildren2 = gameObject2.GetComponentsInChildren<ParticleSystem>();
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				HotBehaviour.Destroy(componentsInChildren2[j]);
			}
			BoxCollider componentInChildren2 = gameObject2.GetComponentInChildren<BoxCollider>();
			float num = componentInChildren2.size.x * componentInChildren2.transform.localScale.x;
			float num2 = 0f;
			num2 = componentInChildren2.size.z * componentInChildren2.transform.localScale.z;
			Vector3 localScale = gameObject.transform.localScale;
			float num3 = 1f;
			float num4 = num3 / Mathf.Max(num, num2);
			if (num > num3 || num2 > num3)
			{
				localScale *= num4;
			}
			gameObject2.transform.localScale = localScale * 100f;
			float num5 = 0.9f;
			int num6 = Mathf.CeilToInt(num * num5 / num3);
			int num7 = Mathf.CeilToInt(num2 * num5 / num3);
			tipsSize.text = num6 + "X" + num7;
			_data.size.x = num6;
			_data.size.y = num7;
			Vector3 vector = Vector3.Scale(componentInChildren2.center, new Vector3(1f, -1f, 0f)) / 2f;
			gameObject2.transform.localPosition += vector;
			_itemGo = gameObject2;
		}
		if (type == BattleEditGridArtType.Card)
		{
			tipsSize.text = GetNumberBasicByCardId(int.Parse(data.id));
		}
		GetComponent<Button>().onClick.AddListener(OnClick);
	}

	public static string GetNumberBasicByCardId(int cardId)
	{
		try
		{
			if (Define.CardIdIsSelf(cardId))
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardEliteConfig.get_Item(cardId).get_Item(0);
				return readOnlyDictionary.get_Item("number_basic");
			}
			IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicMonsterEliteConfig.get_Item(cardId).get_Item(0);
			return readOnlyDictionary2.get_Item("number_basic");
		}
		catch
		{
			Debug.LogError(cardId + "  没有elite 0");
			return string.Empty;
		}
	}

	public void Selected()
	{
		GetComponent<Image>().color = Color.green;
	}

	public void OnClick()
	{
		_cbSelect(_data);
	}

	public static void AdapterRotateByCamera(GameObject go, float cameraRotate)
	{
		Transform transform = go.transform.Find("content/Spine");
		transform.localEulerAngles = new Vector3(cameraRotate, 0f, 0f);
		Transform transform2 = go.transform.Find("content/Quad");
		if (transform2 != null)
		{
			transform2.localEulerAngles = new Vector3(cameraRotate, 0f, 0f);
		}
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		materialPropertyBlock.SetFloat("_DepthAngle", -60f);
		Renderer component = transform.GetComponent<Renderer>();
		if ((bool)component)
		{
			component.SetPropertyBlock(materialPropertyBlock);
		}
	}
}
