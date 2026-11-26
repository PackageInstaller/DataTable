using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class MapMiniAreaBlockNode : MapNode
{
	public int order;

	public new string name;

	public bool controlByUnlockEffect;

	public const string PATH_AREABLOCKNODE_MINI = "UI/Pages/Map/BigMap/miniAreaBlockNode.prefab";

	private new GameObject go;

	private new RectTransform trans;

	private GameObject areaNameGo;

	private GameObject decorateGo;

	private LTextMeshProUGUI txtNode;

	private CanvasGroup canvasGroup;

	private Animation _animation;

	private new LImage imgNode;

	private LuaTable m_SceneStore = LuaShitManager.GetTable("L_SceneStore");

	public MapMiniAreaBlockNode()
	{
	}

	public MapMiniAreaBlockNode(int type)
		: base(type)
	{
		base.type = type;
	}

	public void SetData(LuaTable data)
	{
		if (data != null)
		{
			order = data.Get<int>("order");
			name = data.Get<string>("name");
		}
	}

	public override void SetName(string name)
	{
		this.name = name;
	}

	public override string GetName()
	{
		return name;
	}

	public override int GetType()
	{
		return type;
	}

	public override void SetShow(bool canShow)
	{
		if (!controlByUnlockEffect && go != null && canvasGroup != null)
		{
			if (!canShow && _animation != null)
			{
				_animation.Stop();
			}
			canvasGroup.alpha = (canShow ? 1 : 0);
		}
	}

	public override void SetIsUnlock(bool isUnlock)
	{
		base.isUnlock = isUnlock;
	}

	public override void Generate(Transform parent, bool isMiniMap)
	{
		GenerateNode(parent, isMiniMap);
	}

	private void GenerateNode(Transform parent, bool isMiniMap = false)
	{
		controlByUnlockEffect = false;
		go = loader.Spawn("UI/Pages/Map/BigMap/miniAreaBlockNode.prefab");
		if (go == null)
		{
			MJLog.LogError("[MapNode] GenerateNode failed! go is null. PATH={0}, type={1}, id={2}, loader={3}", PATH_MAPNODE, type, id, (loader != null) ? "valid" : "null");
			return;
		}
		trans = go.GetComponent<RectTransform>();
		decorateGo = trans.Find("decorate").gameObject;
		Transform transform = trans.Find("areaName");
		if (transform != null)
		{
			areaNameGo = transform.gameObject;
			txtNode = areaNameGo.GetComponent<LTextMeshProUGUI>();
		}
		canvasGroup = go.GetComponent<CanvasGroup>();
		_animation = go.GetComponent<Animation>();
		trans.Reset(parent);
		trans.offsetMax = Vector2.zero;
		trans.offsetMin = Vector2.zero;
		trans.SetScale(1f, 1f, 1f);
		trans.localPosition = Vector3.zero;
		go.name = id.ToString();
		if (!string.IsNullOrEmpty(name) && txtNode != null)
		{
			txtNode.text = name;
		}
		else
		{
			txtNode.text = "";
		}
		decorateGo.ActiveTrans(isActive: false);
		if (canvasGroup != null)
		{
			canvasGroup.alpha = 0f;
		}
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		bool result = true;
		if (filterMarkId > 0 && !WorldAdapter.CheckConditionIsComplete(TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMarkId).unlockCondition, isGroup: true))
		{
			return false;
		}
		return result;
	}

	public override void RefreshLockState()
	{
		if (id != 0)
		{
			bool show = m_SceneStore.DoFunc<int, bool>("getPointIsUnlock", id);
			SetShow(show);
		}
	}

	public void SetEffectStatus(bool show)
	{
		controlByUnlockEffect = show;
		if (go != null)
		{
			go.transform.ActiveTrans(show);
		}
	}

	public override void RefreshState(MapBuilderData mapData)
	{
		if (!(go == null))
		{
			float percent = mapData.GetPercent();
			bool show = percent <= 1f && percent > 0.33f;
			SetShow(show);
		}
	}

	public override void RefreshRelativeHeightPos(bool canShow, int index)
	{
	}

	public override void SetSize(Vector2 size)
	{
	}

	public override void RefreshPosByMapData(MapBuilderData mapData)
	{
		if (trans != null && mapData != null)
		{
			Vector3 vector = mapData.WorldToLocal(configPos);
			trans.SetAnchoredPosition(vector.x, vector.y);
			trans.SetScale(1f / mapData.imgScale, 1f / mapData.imgScale, 1f / mapData.imgScale);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	public override void OnDestroy()
	{
		m_Loader?.Recycle(go);
		base.OnDestroy();
	}
}
