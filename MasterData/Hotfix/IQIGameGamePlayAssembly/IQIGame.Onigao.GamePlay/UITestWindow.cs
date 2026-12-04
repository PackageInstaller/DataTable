using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UITestWindow : UIBaseWindow
{
	protected class UIB_UITestWindow
	{
		public ExImage image { get; protected set; }

		public ExButton btn_Blur { get; protected set; }

		public ExButton btn_PlayVideo { get; protected set; }

		public ExButton btn_StopVideo { get; protected set; }

		public RectTransform[] array { get; protected set; }

		public ExLoopVerticalScrollRect verticalLoopScroll { get; protected set; }

		public GameObject listItem { get; protected set; }

		public ExRawImage img_VideoTest { get; protected set; }

		public ExButton btn_Live2D { get; protected set; }

		public ExCanvas live2DBack { get; protected set; }

		public ExCanvas live2D { get; protected set; }

		public ExCanvas live2DFront { get; protected set; }

		public Transform live2DParent { get; protected set; }

		protected virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image", out var value);
			image = value;
			__binding.TryGetVariableValue<ExButton>("btn_Blur", out var value2);
			btn_Blur = value2;
			__binding.TryGetVariableValue<ExButton>("btn_PlayVideo", out var value3);
			btn_PlayVideo = value3;
			__binding.TryGetVariableValue<ExButton>("btn_StopVideo", out var value4);
			btn_StopVideo = value4;
			Variable variableByName = __binding.GetVariableByName("array");
			array = new RectTransform[variableByName?.arrayValueCount ?? 0];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = variableByName.variableArray.GetValue<RectTransform>(i);
			}
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("verticalLoopScroll", out var value5);
			verticalLoopScroll = value5;
			__binding.TryGetVariableValue<GameObject>("listItem", out var value6);
			listItem = value6;
			__binding.TryGetVariableValue<ExRawImage>("img_VideoTest", out var value7);
			img_VideoTest = value7;
			__binding.TryGetVariableValue<ExButton>("btn_Live2D", out var value8);
			btn_Live2D = value8;
			__binding.TryGetVariableValue<ExCanvas>("live2DBack", out var value9);
			live2DBack = value9;
			__binding.TryGetVariableValue<ExCanvas>("live2D", out var value10);
			live2D = value10;
			__binding.TryGetVariableValue<ExCanvas>("live2DFront", out var value11);
			live2DFront = value11;
			__binding.TryGetVariableValue<Transform>("live2DParent", out var value12);
			live2DParent = value12;
		}

		public virtual void StartBinding(GameObject __go)
		{
			ObjectBinding component = __go.GetComponent<ObjectBinding>();
			if (component != null)
			{
				InitBinding(component);
			}
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UITestWindow",
		parentPath = "NoPack",
		layer = EUILayer.Normal
	};

	private LoopScrollAdapter<UINTestScrollItem> _loopScrollAdapter;

	private UIItemPool<UINTestScrollItem> _listItemPool;

	private VideoPlayerForUI videoPlayer;

	private int l2dID = -1;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UITestWindow ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UITestWindow();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
		ui.btn_Blur.AddClickEvent(() =>
		{
			ShowBlurTest().Forget();
		});
		ui.btn_PlayVideo.AddClickEvent(() =>
		{
			PlayVideoTest().Forget();
		});
		ui.btn_StopVideo.AddClickEvent(StopVideoTest);
		ui.btn_Live2D.AddClickEvent(CreateLive2D);
		TestLoopScrollView();
		TestNormalListView();
	}

	protected override void OnShow(UIBaseData data)
	{
		ui.live2DBack.UpdateSortingOrderByParent();
		ui.live2D.UpdateSortingOrderByParent();
		ui.live2DFront.UpdateSortingOrderByParent();
	}

	protected override void OnHide()
	{
	}

	private void TestLoopScrollView()
	{
		_loopScrollAdapter = new LoopScrollAdapter<UINTestScrollItem>(ui.verticalLoopScroll, this, OnScrollItemChanged);
		_loopScrollAdapter.RefillCells(100);
	}

	private void OnScrollItemChanged(UINTestScrollItem item, int index)
	{
		item.RefreshScrollItem(index);
	}

	public void TestNormalListView()
	{
		_listItemPool = InitPool<UINTestScrollItem>(ui.listItem);
		RefreshNormalListView();
	}

	public void RefreshNormalListView()
	{
		_listItemPool.HideAll();
		for (int i = 0; i < 20; i++)
		{
			_listItemPool.GetOne().RefreshScrollItem(i);
		}
	}

	private async UniTask ShowBlurTest()
	{
		await ManagerCenter.UI.ShowWindowAsync<UIBlurTest>();
	}

	private async UniTask PlayVideoTest()
	{
		if (videoPlayer == null)
		{
			videoPlayer = ManagerCenter.Video.GetVideoPlayerForUI();
			ui.img_VideoTest.gameObject.SetActive(value: true);
			videoPlayer.SetVideoTarget(ui.img_VideoTest);
			await videoPlayer.Play("video_test");
			StopVideoTest();
			LogGame.LogError("视频播放完成！");
		}
	}

	private void StopVideoTest()
	{
		if (videoPlayer != null)
		{
			videoPlayer.StopVideo();
			videoPlayer = null;
			ui.img_VideoTest.gameObject.SetActive(value: false);
		}
	}

	private void CreateLive2D()
	{
		if (l2dID <= 0)
		{
			l2dID = Singleton<UniAnimModule>.Instance.Create(UniAnimType.Live2D, "Live2DTest", ui.live2DParent, ui.live2D.currCav.sortingLayerName, ui.live2D.currCav.sortingOrder);
			return;
		}
		Singleton<UniAnimModule>.Instance.Remove(l2dID);
		l2dID = -1;
	}

	protected override void OnDispose()
	{
	}
}
