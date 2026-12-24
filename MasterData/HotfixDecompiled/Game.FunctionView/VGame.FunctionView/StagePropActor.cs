namespace VGame.FunctionView
{
	public sealed class StagePropActor : StageActor
	{
		private string _prefabPath;

		private string _parentActorKey;

		private string _parentPath;

		private int _layer = -1;

		public override bool Matches(StageActorConfig config)
		{
			int num;
			if (config != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0095;
			IL_0095:
			num = 4;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (config.ParentActorKey == _parentActorKey)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					return config.Layer == _layer;
				case 2:
					if (config.PrefabPath == _prefabPath)
					{
						num = 1;
						continue;
					}
					break;
				default:
					if (config.ActorType == (EStageActorType)2)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					if (config.ParentPath == _parentPath)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					return (byte)(0) != 0;
				}
				break;
			}
			goto IL_0095;
		}

		public override bool Setup(StageActorConfig config, Transform parent)
		{
			int num = 6;
			GameObject gameObject2 = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					Log.LogError((string)("[Stage] 场景物件 {0} Prefab 路径为空"), (string)(Key));
					return (byte)(0) != 0;
				case 2:
					gameObject2 = DialogueUtil.GetPreloadedAsset<GameObject>((string)(config.PrefabPath));
					num = ((UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null) ? 0 : 3);
					break;
				case 4:
					StageActor.SetLayerRecursive((GameObject)(gameObject), (config.Layer), (List<KeyValuePair<GameObject, int>>)(null));
					goto IL_008a;
				case 0:
					Log.LogError((string)("[Stage] 场景物件 {0} Prefab 未预载: {1}"), (string)(Key), (string)(config.PrefabPath));
					return (byte)(0) != 0;
				case 3:
					gameObject = UnityEngine.Object.Instantiate((GameObject)(gameObject2), (Transform)(parent), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((UnityEngine.Object)(gameObject)).name = (string)(((UnityEngine.Object)(gameObject2)).name);
					_prefabPath = config.PrefabPath;
					_parentActorKey = config.ParentActorKey;
					_parentPath = config.ParentPath;
					_layer = config.Layer;
					Go = gameObject;
					if (config.Layer >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					goto IL_008a;
				default:
					num = (string.IsNullOrEmpty(config.PrefabPath) ? 5 : 2);
					break;
				case 1:
					{
						((StageActor)(this)).SetupAnimator((GameObject)(gameObject));
						return (byte)(1) != 0;
					}
					IL_008a:
					num = 1;
					break;
				}
			}
		}

		public override void Release()
		{
			int num = 1;
			GameObject go = default;
			while (true)
			{
				switch (num)
				{
				default:
					go = Go;
					if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((StageActor)(this)).RestoreAnimator();
					Animator = null;
					Go = null;
					ControllerPath = null;
					_prefabPath = null;
					_parentActorKey = null;
					_parentPath = null;
					_layer = -1;
					UnityEngine.Object.Destroy((UnityEngine.Object)(go));
					return;
				}
				num = 0;
			}
		}
	}
}
