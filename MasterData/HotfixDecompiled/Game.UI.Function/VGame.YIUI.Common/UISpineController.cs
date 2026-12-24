namespace VGame.YIUI.Common
{
	public class UISpineController : MonoBehaviour
	{
		private SkeletonGraphic skeletonGraphic;

		private string curSpineName;

		private SkeletonAnimation skeletonAnimation;

		private SkeletonDataAsset curSkeletonDataAsset;

		private Material curMaterial;

		private ALoader _skeletonDataAssetLoader;

		private long loaderLeaseId;

		private unsafe ALoader loader
		{
			get
			{
				int num = 5;
				AssetScopeBinder.LoaderLease loaderLease = default;
				LoaderComponent loaderComponent = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						loaderLease = AssetScopeBinder.AcquireLoader((string)(ZString.Format((string)("{0}_{1}"), (string)("UISpineController"), (((UnityEngine.Object)(this)).GetInstanceID()))));
						num = ((!((AssetScopeBinder.LoaderLease*)((nint)(&loaderLease)))->IsValid) ? 1 : 2);
						continue;
					case 3:
						if (!((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(_skeletonDataAssetLoader), (loaderLeaseId)))
						{
							num = 0;
							continue;
						}
						goto IL_0029;
					case 2:
						_skeletonDataAssetLoader = loaderLease.Loader;
						loaderLeaseId = loaderLease.LeaseId;
						goto IL_0029;
					case 1:
						_skeletonDataAssetLoader = null;
						loaderLeaseId = 0;
						return null;
					case 4:
						{
							return _skeletonDataAssetLoader;
						}
						IL_0029:
						num = 4;
						continue;
					}
					loaderComponent = ET.Singleton<LoaderComponent>.Instance;
					if (loaderComponent != null)
					{
						num = 3;
						continue;
					}
					return null;
				}
			}
		}

		public void Play(SpineType type, string spineName, string animName, bool loop = false, float scaleX = 1f, float scaleY = 1f, int track = 0)
		{
			int num = 2;
			ALoader aLoader = default;
			SkeletonDataAsset skeletonDataAsset = default;
			Material material = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					((Spine.AnimationState)(((SkeletonAnimation)(skeletonAnimation)).AnimationState)).ClearTracks();
					goto IL_01ff;
				case 10:
				{
					((ALoader)(aLoader)).Clear();
					string text2 = ZString.Format((string)("Spine/{0}/{1}/{2}_SkeletonData.asset"), (SpineType)((int)type), (string)(spineName), (string)(spineName));
					skeletonDataAsset = ((ALoader)(aLoader)).Load<SkeletonDataAsset>((string)(text2));
					if ((UnityEngine.Object)(skeletonDataAsset))
					{
						num = 4;
						break;
					}
					return;
				}
				case 3:
					if (((SkeletonAnimation)(skeletonAnimation)).AnimationState != null)
					{
						num = 6;
						break;
					}
					return;
				default:
					if (((UISpineController)(this)).NeedReload((string)(spineName)))
					{
						num = 9;
						break;
					}
					goto IL_0339;
				case 7:
				{
					SkeletonComponents<SkeletonGraphic, SkeletonAnimation> skeletonComponents = SkeletonGraphic.NewSkeletonGraphicGameObject((SkeletonDataAsset)(skeletonDataAsset), (Transform)(((UnityEngine.Component)(this)).transform), (Material)(material), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					skeletonGraphic = skeletonComponents.skeletonRenderer;
					skeletonAnimation = skeletonComponents.skeletonAnimation;
					((MaskableGraphic)(skeletonGraphic)).maskable = (((byte)(1))) != 0;
					((SkeletonGraphic)(skeletonGraphic)).MeshSettings.canvasGroupCompatible = (byte)(1) != 0;
					((SkeletonGraphic)(skeletonGraphic)).MeshSettings.pmaVertexColors = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((Graphic)(skeletonGraphic)).raycastTarget = (((byte)(0))) != 0;
					((SkeletonGraphic)(skeletonGraphic)).Initialize((((byte)(0))) != 0, (((byte)(0))) != 0);
					goto IL_01ff;
				}
				case 11:
					skeletonGraphic.skeletonDataAsset = skeletonDataAsset;
					((Graphic)(skeletonGraphic)).material = (Material)(material);
					((SkeletonGraphic)(skeletonGraphic)).Initialize((((byte)(1))) != 0, (((byte)(0))) != 0);
					((Skeleton)(skeletonGraphic.skeleton)).SetupPose();
					if ((UnityEngine.Object)(skeletonAnimation))
					{
						num = 8;
						break;
					}
					goto IL_01ff;
				case 5:
					((SkeletonDataAsset)(skeletonDataAsset)).GetSkeletonData((((byte)(0))) != 0);
					num = ((!(UnityEngine.Object)(skeletonGraphic)) ? 7 : 11);
					break;
				case 9:
					aLoader = ((UISpineController)(this)).loader;
					if (aLoader != null)
					{
						num = 10;
						break;
					}
					return;
				case 4:
				{
					string text = ZString.Format((string)("Spine/{0}/{1}/{2}_Material.mat"), (SpineType)((int)type), (string)(spineName), (string)(spineName));
					material = ((ALoader)(aLoader)).Load<Material>((string)(text));
					if (!(UnityEngine.Object)(material))
					{
						return;
					}
					num = 5;
					break;
				}
				case 1:
					((Skeleton)(skeletonGraphic.skeleton)).SetScale((scaleX), (scaleY));
					curSkeletonDataAsset = skeletonDataAsset;
					curMaterial = material;
					curSpineName = spineName;
					goto IL_0339;
				case 0:
					if (!(UnityEngine.Object)(skeletonAnimation) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 6:
					{
						((Spine.AnimationState)(((SkeletonAnimation)(skeletonAnimation)).AnimationState)).SetAnimation((track), (string)(animName), ((loop ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_01ff:
					num = 1;
					break;
					IL_0339:
					num = 0;
					break;
				}
			}
		}

		private bool NeedReload(string spineName)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				default:
					num = ((!(curSpineName != spineName)) ? 3 : 4);
					break;
				case 0:
					if ((UnityEngine.Object)(curSkeletonDataAsset))
					{
						num = 5;
						break;
					}
					goto IL_008d;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					if ((UnityEngine.Object)(skeletonGraphic))
					{
						num = 0;
						break;
					}
					goto IL_008d;
				case 5:
					if ((UnityEngine.Object)(curMaterial))
					{
						num = 6;
						break;
					}
					goto IL_008d;
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_008d:
					num = 1;
					break;
				}
			}
		}

		public void Stop()
		{
						goto __obf_state_1342_default;
			__obf_state_1342_1:
				if (((SkeletonAnimation)(skeletonAnimation)).AnimationState == null)
				{
					return;
				}
				goto __obf_state_1342_0;
			__obf_state_1342_default:
				if (!(UnityEngine.Object)(skeletonAnimation) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1342_1;
				}
				return;
			__obf_state_1342_0:
				((Spine.AnimationState)(((SkeletonAnimation)(skeletonAnimation)).AnimationState)).ClearTracks();
				return;


		}

		private void Dispose()
		{
			LoaderComponent loaderComponent = default;
						goto __obf_state_1343_default;
			__obf_state_1343_3:
				((LoaderComponent)(loaderComponent)).Release((ALoader)(_skeletonDataAssetLoader), (loaderLeaseId));
				goto IL_001e;
			__obf_state_1343_2:
				if (((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(_skeletonDataAssetLoader), (loaderLeaseId)))
				{
					goto __obf_state_1343_3;
				}
				goto IL_001e;
			__obf_state_1343_default:
				loaderComponent = ET.Singleton<LoaderComponent>.Instance;
				if (loaderComponent != null)
				{
					goto __obf_state_1343_2;
				}
				goto IL_001e;
			__obf_state_1343_1:
				{
					_skeletonDataAssetLoader = null;
					loaderLeaseId = ExprUtility.Multiply((-1691519837), (0));
					curSkeletonDataAsset = null;
					curMaterial = null;
					curSpineName = string.Empty;
					return;
				}
			IL_001e:
				goto __obf_state_1343_1;


		}

		private void OnDestroy()
		{
			((UISpineController)(this)).Dispose();
		}
	}
}
