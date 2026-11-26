using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapWildBuffBuildNode : MapNode
{
	public TDWorldmap configData;

	private int _collectionId;

	private bool _isMiniMap;

	protected LImage imgIcon;

	protected LImage imgIconCollect;

	protected GameObject goToggleWorking;

	protected LToggle toggleWorking;

	protected LToggle toggleFullStatus;

	protected GameObject goNotFix;

	protected GameObject goTopHalf;

	protected GameObject goBuildDone;

	public MapWildBuffBuildNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapWildBuffBuildNode.prefab";
		iconBg = "UI/Atlas/AreaMap/tex_areamap_icon_fieldbg.png";
	}

	public MapWildBuffBuildNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapWildBuffBuildNode.prefab";
		iconBg = "UI/Atlas/AreaMap/tex_areamap_icon_fieldbg.png";
	}

	public override void Generate(Transform parent, bool isMiniMap = false)
	{
		_isMiniMap = isMiniMap;
		GenerateNode(parent);
		if (parent != null)
		{
			trans.Reset(parent);
		}
		else
		{
			trans.SetScale(1f, 1f, 1f);
			trans.SetLocalPosition(0f, 0f, 0f);
		}
		go.name = id.ToString();
		RefreshView();
	}

	protected override void GenerateNode(Transform parent)
	{
		go = TakeMiniMapAsyncCellOrSpawn();
		trans = go.GetComponent<RectTransform>();
		BindAniRootFromTrans();
		imgIcon = trans.Find("aniRoot/img_collect/content/tophalf/img_icon").gameObject.GetComponent<LImage>();
		imgNodeBg = trans.Find("aniRoot/img_collect").gameObject.GetComponent<LImage>();
		goNotFix = trans.Find("aniRoot/img_collect/content/tophalf/img_hammer").gameObject;
		btnNode = trans.Find("aniRoot/img_collect/content/tophalf/Button").gameObject.GetComponent<LButton>();
		animation = go.GetComponent<Animation>();
		choose = trans.Find("aniRoot/img_collect/IsChoose").gameObject;
		chooseParent = choose.GetComponent<RectTransform>();
		traceEffect = go.GetComponent<UIEffectControl>();
		location = trans.Find("aniRoot/img_collect/content/tophalf/img_icon/location").gameObject;
		locationTrans = location.GetComponent<RectTransform>();
		goTopHalf = trans.Find("aniRoot/img_collect/content/tophalf").gameObject;
		goBuildDone = trans.Find("aniRoot/img_collect/content/tophalf/img_buildDone").gameObject;
		trans.Find("aniRoot/img_collect").transform.localScale = Vector3.one;
	}

	public int GetCollectionId()
	{
		return _collectionId;
	}

	public void SetCollectionId(int collectId)
	{
		_collectionId = collectId;
		int worldFilterMarkId = GetWorldFilterMarkId();
		if (worldFilterMarkId > 0)
		{
			TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(worldFilterMarkId);
			iconPath = data.icon[0];
			iconBg = data.iconBg[0];
		}
	}

	public int GetWorldFilterMarkId()
	{
		if (configData.filterMark <= 0)
		{
			return filterMarkId;
		}
		return configData.filterMark;
	}

	public (bool, int) GetIsHadBuild()
	{
		WildBuffBuildStore wildBuffBuildStore = AzurWorld.HomeMgr.GetWildBuffBuildStore();
		bool flag = wildBuffBuildStore.OnIsHadBuildByCollectId(_collectionId);
		int item = 0;
		if (flag)
		{
			item = wildBuffBuildStore.OnGetBuffBuildIdByCollectId(_collectionId);
		}
		return (flag, item);
	}

	private new void RefreshView()
	{
		if (_isMiniMap)
		{
			goTopHalf.SetActive(value: false);
		}
		else
		{
			goTopHalf.SetActive(value: true);
			imgIcon.LoadSprite(iconPath);
			bool item = GetIsHadBuild().Item1;
			goNotFix.ActiveTrans(!item);
			goBuildDone.ActiveTrans(item);
		}
		imgNodeBg.LoadSprite(iconBg);
	}

	public override void SetSize(Vector2 size)
	{
		trans.Find("aniRoot/img_collect").transform.localScale = new Vector3(0.7f, 0.7f, 1f);
	}

	public override void OnReset()
	{
		base.OnReset();
		configData = default;
		_collectionId = 0;
		_isMiniMap = false;
		imgIcon = null;
		imgIconCollect = null;
		goToggleWorking = null;
		toggleWorking = null;
		toggleFullStatus = null;
		goNotFix = null;
		goTopHalf = null;
		goBuildDone = null;
	}
}
