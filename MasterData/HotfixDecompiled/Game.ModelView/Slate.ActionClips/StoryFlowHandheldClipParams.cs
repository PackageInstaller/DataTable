namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowHandheldClipParams
	{
		[UnityEngine.Header("资产来源")]
		[Tooltip("配表 ID：从手持物配表下拉选择（配表是唯一真值）；直填资源 ID：一次性资产免填表")]
		public StoryFlowAssetRefSource assetSource;

		[Tooltip("手持物配表 ID；下拉列表来自配表")]
		public int handheldId;

		[UnityEngine.Header("手部动画覆写")]
		[Tooltip("关闭 = 本 Clip 不派生手部覆写主张（如该手另有动画安排）；换配表行时按行内容推导")]
		public bool useHandOverride = (byte)(1) != 0;

		[Tooltip("手部覆写动画的 addressable 资源 ID；空 = 不派生手部覆写")]
		public string handOverrideAddressableId = "";

		[SerializeField]
		private AnimationClip resolvedOverrideAnim;

		[Tooltip("派生右手覆写主张（需要配置覆写动画资源 ID）")]
		public bool overwriteRightHand;

		[Tooltip("派生左手覆写主张（需要配置覆写动画资源 ID）")]
		public bool overwriteLeftHand;

		[UnityEngine.Header("手持物")]
		[Tooltip("关闭 = 本 Clip 不挂载手持物实例（如只要手型不挂物）；换配表行时按行内容推导")]
		public bool useHandheldObject = (byte)(1) != 0;

		[Tooltip("手持物 prefab 的 addressable 资源 ID")]
		public string prefabAddressableId = "";

		[SerializeField]
		private GameObject resolvedHandheldPrefab;

		[UnityEngine.Header("手持物 挂点相关")]
		[Tooltip("字符串直填：配表骨骼名（按名递归查找骨骼，手持物挂点的当前语义）；预制列表：统一挂点入口（相机挂点体系）下拉")]
		public StoryFlowHandheldAnchorInputMode anchorInputMode;

		[Tooltip("挂点骨骼名（Bip01 Biped 统一骨架命名，如 Bip01_R_Hand），运行时按名递归查找骨骼")]
		public string anchorName = "";

		[Tooltip("挂点名；下拉来自统一挂点入口（挂点配表 / 角色挂点声明）")]
		public string anchorPresetName = "";

		public Vector3 positionOffset = Vector3.zero;

		public Vector3 rotationOffset = Vector3.zero;

		public Vector3 localScale = Vector3.one;

		[UnityEngine.Header("手持物动画")]
		[Tooltip("关闭 = 手持物实例保持默认姿态（静态物）；默认关 = 对齐旧版 useHoldObjectAnim 初始值")]
		public bool useObjectAnimation;

		[Tooltip("手持物自身动画的 addressable 资源 ID；空 = 无物体动画")]
		public string objectAnimationAddressableId = "";

		[SerializeField]
		private AnimationClip resolvedObjectAnimation;

		private readonly StoryFlowHandheldConfigCache _configCache = new StoryFlowHandheldConfigCache();

		private bool IsConfigMode => assetSource == (StoryFlowAssetRefSource)(0);

		private bool IsAddressableMode => assetSource == (StoryFlowAssetRefSource)(1);

		private bool showDirectOverrideAnim
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return useHandOverride;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((!((StoryFlowHandheldClipParams)(this)).IsAddressableMode) ? 0 : 2);
				}
			}
		}

		private bool showDirectPrefab
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return useHandheldObject;
					case 2:
						return (byte)(0) != 0;
					}
					num = (((StoryFlowHandheldClipParams)(this)).IsAddressableMode ? 1 : 2);
				}
			}
		}

		private bool showDirectObjectAnim
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return useObjectAnimation;
					case 2:
						return (byte)(0) != 0;
					}
					num = (((StoryFlowHandheldClipParams)(this)).IsAddressableMode ? 1 : 2);
				}
			}
		}

		private bool showConfigOverrideDisplay
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return useHandOverride;
					case 1:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((!((StoryFlowHandheldClipParams)(this)).IsConfigMode) ? 1 : 0);
				}
			}
		}

		private bool showConfigPrefabDisplay
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return useHandheldObject;
					case 1:
						return (byte)(0) != 0;
					}
					num = (((StoryFlowHandheldClipParams)(this)).IsConfigMode ? 0 : 1);
				}
			}
		}

		private bool showConfigObjectAnimDisplay
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return useObjectAnimation;
					case 1:
						return (byte)(0) != 0;
					}
					num = (((StoryFlowHandheldClipParams)(this)).IsConfigMode ? 0 : 1);
				}
			}
		}

		private bool showDirectAnchorInput
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return anchorInputMode == (StoryFlowHandheldAnchorInputMode)(0);
					case 0:
						return (byte)(0) != 0;
					}
					num = ((!useHandheldObject) ? 0 : 2);
				}
			}
		}

		private bool showPresetAnchorInput
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return anchorInputMode == (StoryFlowHandheldAnchorInputMode)ExprUtility.Xor((-2097817526), (-2097817525));
					case 1:
						return (byte)(0) != 0;
					}
					num = ((!useHandheldObject) ? 1 : 0);
				}
			}
		}

		private string effectiveAnchorName
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return anchorName;
					case 1:
						return anchorPresetName;
					}
					num = ((anchorInputMode != (StoryFlowHandheldAnchorInputMode)ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 1);
				}
			}
		}

		private void RefreshResolvedDisplays()
		{
			int num = 9;
			StoryFlowHandheldClipParams storyFlowHandheldClipParams8 = default;
			StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset resolvedHandheldAsset = default;
			StoryFlowHandheldClipParams storyFlowHandheldClipParams9 = default;
			object obj6 = default;
			StoryFlowHandheldClipParams storyFlowHandheldClipParams5 = default;
			StoryFlowHandheldClipParams storyFlowHandheldClipParams6 = default;
			object obj4 = default;
			StoryFlowHandheldClipParams storyFlowHandheldClipParams3 = default;
			StoryFlowHandheldClipParams storyFlowHandheldClipParams = default;
			object obj = default;
			while (true)
			{
				StoryFlowHandheldClipParams storyFlowHandheldClipParams7;
				object obj5;
				StoryFlowHandheldClipParams storyFlowHandheldClipParams4;
				object obj3;
				StoryFlowHandheldClipParams storyFlowHandheldClipParams2;
				object obj2;
				switch (num)
				{
				case 2:
					storyFlowHandheldClipParams7 = storyFlowHandheldClipParams8;
					obj5 = null;
					goto IL_00c2;
				default:
					resolvedHandheldAsset = ((StoryFlowHandheldClipParams)(this)).ResolveAssetRaw();
					if (!resolvedHandheldAsset.isValid)
					{
						storyFlowHandheldClipParams8 = this;
						num = 2;
					}
					else
					{
						storyFlowHandheldClipParams8 = this;
						num = 6;
					}
					break;
				case 6:
					storyFlowHandheldClipParams7 = storyFlowHandheldClipParams8;
					obj5 = resolvedHandheldAsset.handOverrideAnimation;
					goto IL_00c2;
				case 7:
					storyFlowHandheldClipParams9.resolvedOverrideAnim = (AnimationClip)obj6;
					if (!resolvedHandheldAsset.isValid)
					{
						storyFlowHandheldClipParams5 = this;
						num = 5;
					}
					else
					{
						storyFlowHandheldClipParams5 = this;
						num = 0;
					}
					break;
				case 0:
					storyFlowHandheldClipParams4 = storyFlowHandheldClipParams5;
					obj3 = resolvedHandheldAsset.prefab;
					goto IL_00ea;
				case 1:
					storyFlowHandheldClipParams6.resolvedHandheldPrefab = (GameObject)obj4;
					if (!resolvedHandheldAsset.isValid)
					{
						storyFlowHandheldClipParams3 = this;
						num = 4;
					}
					else
					{
						storyFlowHandheldClipParams3 = this;
						num = 8;
					}
					break;
				case 5:
					storyFlowHandheldClipParams4 = storyFlowHandheldClipParams5;
					obj3 = null;
					goto IL_00ea;
				case 4:
					storyFlowHandheldClipParams2 = storyFlowHandheldClipParams3;
					obj2 = null;
					goto IL_0113;
				case 8:
					storyFlowHandheldClipParams2 = storyFlowHandheldClipParams3;
					obj2 = resolvedHandheldAsset.objectAnimation;
					goto IL_0113;
				case 3:
					{
						storyFlowHandheldClipParams.resolvedObjectAnimation = (AnimationClip)obj;
						return;
					}
					IL_0113:
					obj = obj2;
					storyFlowHandheldClipParams = storyFlowHandheldClipParams2;
					num = 3;
					break;
					IL_00ea:
					obj4 = obj3;
					storyFlowHandheldClipParams6 = storyFlowHandheldClipParams4;
					num = 1;
					break;
					IL_00c2:
					obj6 = obj5;
					storyFlowHandheldClipParams9 = storyFlowHandheldClipParams7;
					num = 7;
					break;
				}
			}
		}

		private void OnHandheldConfigChanged()
		{
			int num = 0;
			StoryFlowHandheldClipParams storyFlowHandheldClipParams7 = default;
			StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset resolvedHandheldAsset = default;
			StoryFlowHandheldClipParams storyFlowHandheldClipParams4 = default;
			StoryFlowHandheldClipParams storyFlowHandheldClipParams2 = default;
			StoryFlowHandheldClipParams storyFlowHandheldClipParams9 = default;
			int num7 = default;
			StoryFlowHandheldClipParams storyFlowHandheldClipParams5 = default;
			int num4 = default;
			StoryFlowHandheldClipParams storyFlowHandheldClipParams6 = default;
			int num5 = default;
			while (true)
			{
				StoryFlowHandheldClipParams storyFlowHandheldClipParams8;
				int num6;
				StoryFlowHandheldClipParams storyFlowHandheldClipParams3;
				int num3;
				StoryFlowHandheldClipParams storyFlowHandheldClipParams;
				int num2;
				switch (num)
				{
				case 3:
					storyFlowHandheldClipParams8 = storyFlowHandheldClipParams7;
					num6 = 0;
					goto IL_023e;
				case 4:
					anchorInputMode = (StoryFlowHandheldAnchorInputMode)ExprUtility.Multiply((-1691519837), (0));
					anchorName = resolvedHandheldAsset.anchorName;
					anchorPresetName = "";
					positionOffset = resolvedHandheldAsset.positionOffset;
					rotationOffset = resolvedHandheldAsset.rotationOffset;
					localScale = resolvedHandheldAsset.localScale;
					return;
				case 10:
					storyFlowHandheldClipParams8 = storyFlowHandheldClipParams7;
					num6 = ((UnityEngine.Object)(resolvedHandheldAsset.prefab) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_023e;
				case 11:
					storyFlowHandheldClipParams3 = storyFlowHandheldClipParams4;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0267;
				case 6:
					storyFlowHandheldClipParams = storyFlowHandheldClipParams2;
					num2 = 0;
					goto IL_0216;
				case 9:
					storyFlowHandheldClipParams3 = storyFlowHandheldClipParams4;
					num3 = ((UnityEngine.Object)(resolvedHandheldAsset.objectAnimation) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_0267;
				case 5:
					storyFlowHandheldClipParams9.useHandheldObject = (byte)num7 != 0;
					if (useHandheldObject)
					{
						storyFlowHandheldClipParams4 = this;
						num = 9;
					}
					else
					{
						storyFlowHandheldClipParams4 = this;
						num = 11;
					}
					continue;
				case 1:
					storyFlowHandheldClipParams5.useObjectAnimation = (byte)num4 != 0;
					if (!resolvedHandheldAsset.isValid)
					{
						return;
					}
					num = 12;
					continue;
				case 7:
					storyFlowHandheldClipParams6.useHandOverride = (byte)num5 != 0;
					if (resolvedHandheldAsset.isValid)
					{
						storyFlowHandheldClipParams7 = this;
						num = 10;
					}
					else
					{
						storyFlowHandheldClipParams7 = this;
						num = 3;
					}
					continue;
				case 12:
					overwriteRightHand = ((StoryFlowHandOverrideTargets)((int)resolvedHandheldAsset.overrideTargets)).Includes((StoryFlowHandOverrideTargets)(1));
					overwriteLeftHand = ((StoryFlowHandOverrideTargets)((int)resolvedHandheldAsset.overrideTargets)).Includes((StoryFlowHandOverrideTargets)(2));
					num = ((!useHandheldObject) ? 2 : 4);
					continue;
				case 8:
					storyFlowHandheldClipParams = storyFlowHandheldClipParams2;
					num2 = ((UnityEngine.Object)(resolvedHandheldAsset.handOverrideAnimation) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_0216;
				case 2:
					{
						anchorName = "";
						anchorPresetName = "";
						positionOffset = Vector3.zero;
						rotationOffset = Vector3.zero;
						localScale = Vector3.zero;
						return;
					}
					IL_0267:
					num4 = num3;
					storyFlowHandheldClipParams5 = storyFlowHandheldClipParams3;
					num = 1;
					continue;
					IL_023e:
					num7 = num6;
					storyFlowHandheldClipParams9 = storyFlowHandheldClipParams8;
					num = 5;
					continue;
					IL_0216:
					num5 = num2;
					storyFlowHandheldClipParams6 = storyFlowHandheldClipParams;
					num = 7;
					continue;
				}
				resolvedHandheldAsset = ((StoryFlowHandheldClipParams)(this)).ResolveAssetRaw();
				((StoryFlowHandheldClipParams)(this)).RefreshResolvedDisplays();
				if (resolvedHandheldAsset.isValid)
				{
					storyFlowHandheldClipParams2 = this;
					num = 8;
				}
				else
				{
					storyFlowHandheldClipParams2 = this;
					num = 6;
				}
			}
		}

		internal StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset ResolveAssetRaw()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((StoryFlowHandheldConfigCache)(_configCache)).ResolveByConfigId((handheldId));
				case 1:
					return ((StoryFlowHandheldConfigCache)(_configCache)).ResolveByAddressable((string)(prefabAddressableId), (string)(objectAnimationAddressableId), (string)(handOverrideAddressableId), (string)(((StoryFlowHandheldClipParams)(this)).effectiveAnchorName), (positionOffset), (rotationOffset), (localScale), (StoryFlowHandOverrideTargets)((int)((StoryFlowHandheldClipParams)(this)).ComposeOverrideTargets()));
				}
				num = ((assetSource == (StoryFlowAssetRefSource)(1)) ? 1 : 2);
			}
		}

		internal StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset ApplySecondPassConfig(in StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset asset)
		{
			int num = 26;
			object obj30 = default;
			AnimationClip animationClip28 = default;
			AnimationClip animationClip27 = default;
			object obj29 = default;
			Vector3 vector20 = default;
			Vector3 vector19 = default;
			object obj38 = default;
			AnimationClip animationClip36 = default;
			AnimationClip animationClip38 = default;
			object obj40 = default;
			bool flag = default;
			object obj5 = default;
			AnimationClip animationClip4 = default;
			AnimationClip animationClip2 = default;
			object obj3 = default;
			object obj11 = default;
			AnimationClip animationClip10 = default;
			AnimationClip animationClip12 = default;
			object obj13 = default;
			Vector3 vector6 = default;
			object obj42 = default;
			object obj7 = default;
			AnimationClip animationClip22 = default;
			object obj15 = default;
			AnimationClip animationClip14 = default;
			AnimationClip animationClip16 = default;
			object obj17 = default;
			Vector3 vector9 = default;
			Vector3 vector11 = default;
			Vector3 vector13 = default;
			object obj26 = default;
			AnimationClip animationClip24 = default;
			AnimationClip animationClip26 = default;
			object obj28 = default;
			Vector3 vector16 = default;
			Vector3 vector18 = default;
			object obj9 = default;
			AnimationClip animationClip6 = default;
			AnimationClip animationClip8 = default;
			object obj33 = default;
			AnimationClip animationClip31 = default;
			AnimationClip animationClip29 = default;
			object obj31 = default;
			Vector3 vector25 = default;
			Vector3 vector23 = default;
			Vector3 vector21 = default;
			object obj19 = default;
			object obj50 = default;
			AnimationClip animationClip20 = default;
			object obj49 = default;
			object obj20 = default;
			object obj45 = default;
			object obj46 = default;
			object obj22 = default;
			AnimationClip animationClip18 = default;
			AnimationClip animationClip17 = default;
			object obj21 = default;
			Vector3 vector14 = default;
			object obj24 = default;
			bool isValid = default;
			int num3 = default;
			object prefab = default;
			AnimationClip objectAnimation = default;
			AnimationClip handOverrideAnimation = default;
			object obj = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			Vector3 vector3 = default;
			int overrideTargets = default;
			while (true)
			{
				object obj34;
				AnimationClip animationClip32;
				AnimationClip animationClip30;
				object obj32;
				Vector3 vector26;
				Vector3 vector24;
				Vector3 vector22;
				object obj10;
				AnimationClip animationClip9;
				AnimationClip animationClip11;
				object obj12;
				Vector3 vector5;
				Vector3 vector7;
				object obj41;
				object obj43;
				object obj6;
				int num2;
				object obj14;
				AnimationClip animationClip13;
				AnimationClip animationClip15;
				object obj16;
				Vector3 vector8;
				Vector3 vector10;
				Vector3 vector12;
				StoryFlowHandOverrideTargets storyFlowHandOverrideTargets;
				object obj2;
				AnimationClip animationClip;
				AnimationClip animationClip3;
				object obj4;
				Vector3 vector4;
				object obj8;
				AnimationClip animationClip5;
				AnimationClip animationClip7;
				string text;
				object obj18;
				object obj47;
				object obj48;
				switch (num)
				{
				case 27:
					obj34 = obj30;
					animationClip32 = animationClip28;
					animationClip30 = animationClip27;
					obj32 = obj29;
					vector26 = vector20;
					vector24 = vector19;
					vector22 = localScale;
					goto IL_0471;
				case 20:
				{
					object obj37 = obj38;
					AnimationClip animationClip35 = animationClip36;
					AnimationClip animationClip37 = animationClip38;
					object obj39 = obj40;
					if (!flag)
					{
						obj5 = obj39;
						animationClip4 = animationClip37;
						animationClip2 = animationClip35;
						obj3 = obj37;
						num = 18;
					}
					else
					{
						obj5 = obj39;
						animationClip4 = animationClip37;
						animationClip2 = animationClip35;
						obj3 = obj37;
						num = 28;
					}
					break;
				}
				default:
					num = ((!asset.isValid) ? 4 : 13);
					break;
				case 9:
					obj10 = obj11;
					animationClip9 = animationClip10;
					animationClip11 = animationClip12;
					obj12 = obj13;
					vector5 = vector6;
					vector7 = rotationOffset;
					goto IL_0429;
				case 17:
					obj41 = obj42;
					obj43 = null;
					goto IL_034b;
				case 22:
					obj6 = obj7;
					num2 = ((UnityEngine.Object)(animationClip22) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_0377;
				case 11:
					obj34 = obj30;
					animationClip32 = animationClip28;
					animationClip30 = animationClip27;
					obj32 = obj29;
					vector26 = vector20;
					vector24 = vector19;
					vector22 = asset.localScale;
					goto IL_0471;
				case 6:
					obj14 = obj15;
					animationClip13 = animationClip14;
					animationClip15 = animationClip16;
					obj16 = obj17;
					vector8 = vector9;
					vector10 = vector11;
					vector12 = vector13;
					storyFlowHandOverrideTargets = asset.overrideTargets;
					goto IL_04bf;
				case 12:
				{
					object obj25 = obj26;
					AnimationClip animationClip23 = animationClip24;
					AnimationClip animationClip25 = animationClip26;
					object obj27 = obj28;
					Vector3 vector15 = vector16;
					Vector3 vector17 = vector18;
					if (!flag)
					{
						vector19 = vector17;
						vector20 = vector15;
						obj29 = obj27;
						animationClip27 = animationClip25;
						animationClip28 = animationClip23;
						obj30 = obj25;
						num = 11;
					}
					else
					{
						vector19 = vector17;
						vector20 = vector15;
						obj29 = obj27;
						animationClip27 = animationClip25;
						animationClip28 = animationClip23;
						obj30 = obj25;
						num = 27;
					}
					break;
				}
				case 18:
					obj2 = obj3;
					animationClip = animationClip2;
					animationClip3 = animationClip4;
					obj4 = obj5;
					vector4 = asset.positionOffset;
					goto IL_03e7;
				case 2:
					obj8 = obj9;
					animationClip5 = animationClip6;
					animationClip7 = animationClip8;
					text = asset.anchorName;
					goto IL_03ab;
				case 14:
				{
					object obj52 = obj33;
					AnimationClip animationClip39 = animationClip31;
					AnimationClip animationClip40 = animationClip29;
					object obj53 = obj31;
					Vector3 vector28 = vector25;
					Vector3 vector29 = vector23;
					Vector3 vector30 = vector21;
					if (!flag)
					{
						vector13 = vector30;
						vector11 = vector29;
						vector9 = vector28;
						obj17 = obj53;
						animationClip16 = animationClip40;
						animationClip14 = animationClip39;
						obj15 = obj52;
						num = 6;
					}
					else
					{
						vector13 = vector30;
						vector11 = vector29;
						vector9 = vector28;
						obj17 = obj53;
						animationClip16 = animationClip40;
						animationClip14 = animationClip39;
						obj15 = obj52;
						num = 10;
					}
					break;
				}
				case 13:
					obj19 = ((!useHandheldObject) ? null : asset.prefab);
					num = 23;
					break;
				case 7:
				{
					object obj51 = obj50;
					animationClip20 = (AnimationClip)obj49;
					if (!useHandOverride)
					{
						obj42 = obj51;
						num = 17;
					}
					else
					{
						obj42 = obj51;
						num = 1;
					}
					break;
				}
				case 24:
					obj18 = obj20;
					if (!useObjectAnimation)
					{
						goto IL_0303;
					}
					obj20 = obj18;
					num = 16;
					break;
				case 3:
					obj47 = obj20;
					obj48 = null;
					goto IL_031f;
				case 16:
					obj47 = obj20;
					obj48 = asset.objectAnimation;
					goto IL_031f;
				case 8:
				{
					object obj44 = obj45;
					animationClip22 = (AnimationClip)obj46;
					if (!(UnityEngine.Object)(obj44) != (UnityEngine.Object)(null))
					{
						obj7 = obj44;
						num = 22;
					}
					else
					{
						obj7 = obj44;
						num = 25;
					}
					break;
				}
				case 4:
					return asset;
				case 1:
					obj41 = obj42;
					obj43 = asset.handOverrideAnimation;
					goto IL_034b;
				case 21:
				{
					object obj35 = obj22;
					AnimationClip animationClip33 = animationClip18;
					AnimationClip animationClip34 = animationClip17;
					object obj36 = obj21;
					Vector3 vector27 = vector14;
					if (!flag)
					{
						vector6 = vector27;
						obj13 = obj36;
						animationClip12 = animationClip34;
						animationClip10 = animationClip33;
						obj11 = obj35;
						num = 19;
					}
					else
					{
						vector6 = vector27;
						obj13 = obj36;
						animationClip12 = animationClip34;
						animationClip10 = animationClip33;
						obj11 = obj35;
						num = 9;
					}
					break;
				}
				case 15:
				{
					object obj23 = obj24;
					isValid = (byte)num3 != 0;
					flag = (string.IsNullOrEmpty(((StoryFlowHandheldClipParams)(this)).effectiveAnchorName) ? 1 : 0) == 0;
					AnimationClip animationClip19 = animationClip20;
					AnimationClip animationClip21 = animationClip22;
					if (!flag)
					{
						animationClip8 = animationClip21;
						animationClip6 = animationClip19;
						obj9 = obj23;
						num = 2;
					}
					else
					{
						animationClip8 = animationClip21;
						animationClip6 = animationClip19;
						obj9 = obj23;
						num = 5;
					}
					break;
				}
				case 23:
					obj18 = obj19;
					if (useHandheldObject)
					{
						obj20 = obj18;
						num = 24;
						break;
					}
					goto IL_0303;
				case 10:
					obj14 = obj15;
					animationClip13 = animationClip14;
					animationClip15 = animationClip16;
					obj16 = obj17;
					vector8 = vector9;
					vector10 = vector11;
					vector12 = vector13;
					storyFlowHandOverrideTargets = ((StoryFlowHandheldClipParams)(this)).ComposeOverrideTargets();
					goto IL_04bf;
				case 19:
					obj10 = obj11;
					animationClip9 = animationClip10;
					animationClip11 = animationClip12;
					obj12 = obj13;
					vector5 = vector6;
					vector7 = asset.rotationOffset;
					goto IL_0429;
				case 5:
					obj8 = obj9;
					animationClip5 = animationClip6;
					animationClip7 = animationClip8;
					text = ((StoryFlowHandheldClipParams)(this)).effectiveAnchorName;
					goto IL_03ab;
				case 25:
					obj6 = obj7;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0377;
				case 28:
					obj2 = obj3;
					animationClip = animationClip2;
					animationClip3 = animationClip4;
					obj4 = obj5;
					vector4 = positionOffset;
					goto IL_03e7;
				case 0:
					{
						return new StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset((GameObject)prefab, objectAnimation, handOverrideAnimation, (string)obj, vector, vector2, vector3, (StoryFlowHandOverrideTargets)overrideTargets, isValid);
					}
					IL_03e7:
					vector14 = vector4;
					obj21 = obj4;
					animationClip17 = animationClip3;
					animationClip18 = animationClip;
					obj22 = obj2;
					num = 21;
					break;
					IL_0471:
					vector21 = vector22;
					vector23 = vector24;
					vector25 = vector26;
					obj31 = obj32;
					animationClip29 = animationClip30;
					animationClip31 = animationClip32;
					obj33 = obj34;
					num = 14;
					break;
					IL_04bf:
					overrideTargets = (int)storyFlowHandOverrideTargets;
					vector3 = vector12;
					vector2 = vector10;
					vector = vector8;
					obj = obj16;
					handOverrideAnimation = animationClip15;
					objectAnimation = animationClip13;
					prefab = obj14;
					num = 0;
					break;
					IL_031f:
					obj49 = obj48;
					obj50 = obj47;
					num = 7;
					break;
					IL_0303:
					obj20 = obj18;
					num = 3;
					break;
					IL_0377:
					num3 = num2;
					obj24 = obj6;
					num = 15;
					break;
					IL_0429:
					vector18 = vector7;
					vector16 = vector5;
					obj28 = obj12;
					animationClip26 = animationClip11;
					animationClip24 = animationClip9;
					obj26 = obj10;
					num = 12;
					break;
					IL_034b:
					obj46 = obj43;
					obj45 = obj41;
					num = 8;
					break;
					IL_03ab:
					obj40 = text;
					animationClip38 = animationClip7;
					animationClip36 = animationClip5;
					obj38 = obj8;
					num = 20;
					break;
				}
			}
		}

		private StoryFlowHandOverrideTargets ComposeOverrideTargets()
		{
			int num = 0;
			StoryFlowHandOverrideTargets storyFlowHandOverrideTargets = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (overwriteLeftHand)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					storyFlowHandOverrideTargets = (StoryFlowHandOverrideTargets)((int)storyFlowHandOverrideTargets | 2);
					break;
				case 2:
					storyFlowHandOverrideTargets = (StoryFlowHandOverrideTargets)((int)storyFlowHandOverrideTargets | (1));
					goto IL_0052;
				default:
					{
						storyFlowHandOverrideTargets = (StoryFlowHandOverrideTargets)(0);
						if (overwriteRightHand)
						{
							num = 2;
							continue;
						}
						goto IL_0052;
					}
					IL_0052:
					num = 1;
					continue;
				}
				break;
			}
			return storyFlowHandOverrideTargets;
		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 5;
			object obj4 = default;
			object obj = default;
			object obj6 = default;
			object obj2 = default;
			StoryFlowHandheldConfig? storyFlowHandheldConfig = default;
			while (true)
			{
				object obj5;
				object obj3;
				switch (num)
				{
				case 2:
					StoryFlowHandheldClipParams.AppendDependency((string)(obj4), (List<string>)(lstRes));
					obj = ((!useObjectAnimation) ? null : objectAnimationAddressableId);
					num = 4;
					break;
				case 7:
					StoryFlowHandheldClipParams.AppendDependency((string)(obj6), (List<string>)(lstRes));
					if (!useObjectAnimation)
					{
						obj5 = null;
						goto IL_0169;
					}
					num = 9;
					break;
				case 0:
					obj4 = ((!useHandOverride) ? null : handOverrideAddressableId);
					num = 2;
					break;
				case 1:
					StoryFlowHandheldClipParams.AppendDependency((string)(obj2), (List<string>)(lstRes));
					StoryFlowHandheldClipParams.AppendDependency((string)(storyFlowHandheldConfig.Value.prefabAssetKey), (List<string>)(lstRes));
					return;
				case 6:
					obj3 = storyFlowHandheldConfig.Value.handOverrideAssetKey;
					goto IL_015d;
				default:
					num = (((StoryFlowHandheldClipParams)(this)).IsConfigMode ? 3 : 0);
					break;
				case 9:
					obj5 = storyFlowHandheldConfig.Value.objectAnimationAssetKey;
					goto IL_0169;
				case 8:
					if (useHandOverride)
					{
						num = 6;
						break;
					}
					obj3 = null;
					goto IL_015d;
				case 3:
					storyFlowHandheldConfig = StoryFlowSequencerConfigManager.GetHandheldConfig((handheldId));
					if (storyFlowHandheldConfig.HasValue)
					{
						num = 8;
						break;
					}
					return;
				case 4:
					{
						StoryFlowHandheldClipParams.AppendDependency((string)(obj), (List<string>)(lstRes));
						StoryFlowHandheldClipParams.AppendDependency((string)(prefabAddressableId), (List<string>)(lstRes));
						return;
					}
					IL_0169:
					obj2 = obj5;
					num = 1;
					break;
					IL_015d:
					obj6 = obj3;
					num = 7;
					break;
				}
			}
		}

		private static void AppendDependency(string assetKey, List<string> lstRes)
		{
						goto __obf_state_680_default;
			__obf_state_680_2:
				if (!lstRes.Contains(assetKey))
				{
					goto __obf_state_680_1;
				}
				return;
			__obf_state_680_1:
				lstRes.Add(assetKey);
				return;
			__obf_state_680_default:
				if (!string.IsNullOrEmpty(assetKey))
				{
					goto __obf_state_680_2;
				}
				return;


		}

		private IEnumerable HandheldOptions()
		{
			List<ValueDropdownItem<int>> list = default;
			IReadOnlyList<StoryFlowHandheldOption> readOnlyList = default;
			int num2 = default;
						goto __obf_state_681_default;
			__obf_state_681_0:
				list.Add(new ValueDropdownItem<int>(readOnlyList[num2].displayName, readOnlyList[num2].handheldId));
				num2 = ExprUtility.Add((num2), (1));
				goto IL_001a;
			__obf_state_681_1:
				if (num2 < readOnlyList.Count)
				{
					goto __obf_state_681_0;
				}
				return list;
			__obf_state_681_default:
				{
					list = new List<ValueDropdownItem<int>>();
					readOnlyList = StoryFlowSequencerConfigManager.GetHandheldOptions();
					num2 = 0;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_681_1;


		}

		private IEnumerable AnchorNameOptions()
		{
			List<ValueDropdownItem<string>> list2 = default;
			List<string> list = default;
			int num2 = default;
						goto __obf_state_682_default;
			__obf_state_682_default:
				list2 = new List<ValueDropdownItem<string>>();
				list = new List<string>();
				StoryFlowCharacterManager.GetAvailableAnchorNames((GameObject)(null), (List<string>)(list));
				num2 = 0;
				goto IL_0079;
			__obf_state_682_2:
				list2.Add(new ValueDropdownItem<string>(list[num2], list[num2]));
				num2 += 1;
				goto IL_0079;
			__obf_state_682_0:
				{
					if (num2 < list.Count)
					{
						goto __obf_state_682_2;
					}
					return list2;
				}
			IL_0079:
				goto __obf_state_682_0;


		}
	}
}
