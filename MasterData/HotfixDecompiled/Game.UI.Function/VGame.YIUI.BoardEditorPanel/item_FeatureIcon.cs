namespace VGame.YIUI.BoardEditorPanel
{
	public sealed class item_FeatureIcon : item_FeatureIconBase
	{
		protected override void Initialize()
		{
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
		}

		public unsafe void SetData(CFeature conf)
		{
			CRarityColor cRarityColor = default;
			Color color = default;
						goto __obf_state_921_default;
			__obf_state_921_default:
				cRarityColor = ((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).Get((cfg.Board.ERarityType)((int)((CFeature)(conf)).Rarity));
				((Image)(((item_FeatureIconBase)(this)).u_ComPic_IconImage)).SetImageSpriteByIconStr((string)(((CFeature)(conf)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				UnityEngine.ColorUtility.TryParseHtmlString((string)(((CRarityColor)(cRarityColor)).IconColor), out color);
				((Graphic)(((item_FeatureIconBase)(this)).u_ComPic_IconImage)).color = (color);
				((GameObject)(((item_FeatureIconBase)(this)).u_UIItem_RefCardIcon_1.OwnerGameObject)).SetActive(((((uint)((CFeature)(conf)).AgainstTag > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0);
				if (((CFeature)(conf)).AgainstTag != EAgainstTag.Nan)
				{
					goto __obf_state_921_1;
				}
				goto IL_011e;
			__obf_state_921_1:
				((Item_RefCardIcon_1)(((item_FeatureIconBase)(this)).u_UIItem_RefCardIcon_1)).SetTag((EAgainstTag)((int)((CFeature)(conf)).AgainstTag));
				goto IL_011e;
			__obf_state_921_0:
				{
					((Image)(((item_FeatureIconBase)(this)).u_ComImg_ItemRankImage)).SetImageSpriteByIconStr((string)(((CRarityColor)(cRarityColor)).FeatureBG), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					return;
				}
			IL_011e:
				goto __obf_state_921_0;


		}
	}
}
