namespace VGame.YIUI.Common
{
	public sealed class Item_CoreLogic : Item_CoreLogicBase
	{
		private Action<Item_CoreLogic> _clickCallback;

		public int FeatureId { get; private set; }

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_CoreLogicBase)(this)).u_ComItem_CoreLogicUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClick)));
			((Item_CoreLogic)(this)).SetClickCallback((Action<Item_CoreLogic>)(null));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_CoreLogicBase)(this)).u_ComItem_CoreLogicUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClick)));
		}

		public void SetData(int id)
		{
			((Item_CoreLogic)(this)).FeatureId = (id);
			CFeature cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((id));
			((ETTask)(((Image)(((Item_CoreLogicBase)(this)).u_ComPic_IconImage)).SetImageSpriteByIconStr((string)(((CFeature)(cFeature)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
			((TMP_Text)(((Item_CoreLogicBase)(this)).u_ComTxt_NameTextMeshProUGUI)).SetText((string)(((CFeature)(cFeature)).Name), (((byte)(1))) != 0);
			((UIStateBinder)(((Item_CoreLogicBase)(this)).u_ComColor)).ApplyState(((int)(4 - ((CFeature)(cFeature)).Rarity)));
		}

		public void SetClickCallback(Action<Item_CoreLogic> callback)
		{
			int num = 1;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Graphic)(((Selectable)(((Item_CoreLogicBase)(this)).u_ComItem_CoreLogicUIButton)).targetGraphic)).raycastTarget = ((flag ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
				_clickCallback = callback;
				flag = callback != null;
				((Selectable)(((Item_CoreLogicBase)(this)).u_ComItem_CoreLogicUIButton)).interactable = ((flag ? ((byte)1) : ((byte)0))) != 0;
				if ((UnityEngine.Object)(((Selectable)(((Item_CoreLogicBase)(this)).u_ComItem_CoreLogicUIButton)).targetGraphic) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnClick()
		{
			int num = 0;
			Action<Item_CoreLogic> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action(this);
					return;
				}
				Action<Item_CoreLogic> clickCallback = _clickCallback;
				if (clickCallback == null)
				{
					action = clickCallback;
					num = 1;
				}
				else
				{
					action = clickCallback;
					num = 2;
				}
			}
		}
	}
}
