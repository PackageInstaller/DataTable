namespace StoryFlowSequencer
{
	internal sealed class StoryFlowFacialExpressionFaceDetailBackend : IStoryFlowFaceDetailBackend
	{
		private readonly GameObject _actor;

		private ExpressionController _controller;

		private ActiveExpression _activeExpression;

		private string _characterAssetName;

		private string _currentAssetKey;

		private int _currentFaceDetailId;

		private float _currentWeight;

		private bool _isInitialized;

		public bool isInitialized => _isInitialized;

		public string currentAssetKey => _currentAssetKey;

		public int currentFaceDetailId => _currentFaceDetailId;

		public float currentWeight => _currentWeight;

		public string currentCharacterAssetName => _characterAssetName;

		public bool hasExpressionConfig
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (UnityEngine.Object)(_controller.config) != (UnityEngine.Object)(null);
					case 1:
						return (byte)(0) != 0;
					}
					num = ((UnityEngine.Object)(_controller) != (UnityEngine.Object)(null) ? 2 : 1);
				}
			}
		}

		public StoryFlowFacialExpressionFaceDetailBackend(GameObject actor)
		{
			_actor = actor;
		}

		public bool InitBackend(Animator animator)
		{
			int num = 10;
			object obj10 = default;
			object obj12 = default;
			object obj14 = default;
			object obj7 = default;
			object obj5 = default;
			object obj3 = default;
			object obj2 = default;
			object obj17 = default;
			object obj16 = default;
			object obj = default;
			while (true)
			{
				object obj8;
				object obj6;
				object obj4;
				string text;
				object obj9;
				object obj11;
				object obj13;
				object obj15;
				string text2;
				switch (num)
				{
				case 7:
					obj8 = obj10;
					obj6 = obj12;
					obj4 = obj14;
					text = "有效";
					goto IL_027a;
				default:
					num = (_isInitialized ? 0 : 1);
					break;
				case 14:
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(obj7), (string)(obj5), (string)(obj3), (string)(obj2))), (UnityEngine.Object)(_actor));
					_controller = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					obj8 = obj10;
					obj6 = obj12;
					obj4 = obj14;
					text = "缺失";
					goto IL_027a;
				case 12:
					if (!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0201;
				case 4:
					obj9 = obj17;
					obj11 = obj16;
					obj13 = "，config=";
					if ((UnityEngine.Object)(_controller) != (UnityEngine.Object)(null))
					{
						obj14 = obj13;
						obj12 = obj11;
						obj10 = obj9;
						num = 9;
						break;
					}
					goto IL_0258;
				case 11:
					obj15 = obj;
					text2 = "已找到";
					goto IL_023a;
				case 13:
					if (!(UnityEngine.Object)(_controller.config) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_006e;
				case 2:
					return (byte)(0) != 0;
				case 1:
					if (!(UnityEngine.Object)(_actor) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0201;
				case 0:
					return (byte)(1) != 0;
				case 15:
					obj15 = obj;
					text2 = "未找到";
					goto IL_023a;
				case 9:
					obj9 = obj10;
					obj11 = obj12;
					obj13 = obj14;
					if (!(UnityEngine.Object)(_controller.config) != (UnityEngine.Object)(null))
					{
						goto IL_0258;
					}
					obj14 = obj13;
					obj12 = obj11;
					obj10 = obj9;
					num = 7;
					break;
				case 3:
					_controller = ((GameObject)(_actor)).GetComponentInChildren<ExpressionController>();
					if (!(UnityEngine.Object)(_controller) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_006e;
				case 6:
					if (!(UnityEngine.Object)(_controller) != (UnityEngine.Object)(null))
					{
						obj = "[FaceDetail] Backend 装配探测失败：ExpressionController=";
						num = 15;
					}
					else
					{
						obj = "[FaceDetail] Backend 装配探测失败：ExpressionController=";
						num = 11;
					}
					break;
				case 5:
					{
						_characterAssetName = ((StoryFlowFacialExpressionFaceDetailBackend)(this)).ResolveCharacterAssetName();
						_isInitialized = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return (byte)(1) != 0;
					}
					IL_0201:
					num = 2;
					break;
					IL_027a:
					obj2 = text;
					obj3 = obj4;
					obj5 = obj6;
					obj7 = obj8;
					num = 14;
					break;
					IL_006e:
					num = 6;
					break;
					IL_023a:
					obj16 = text2;
					obj17 = obj15;
					num = 4;
					break;
					IL_0258:
					obj14 = obj13;
					obj12 = obj11;
					obj10 = obj9;
					num = 8;
					break;
				}
			}
		}

		public void DestroyBackend()
		{
			((StoryFlowFacialExpressionFaceDetailBackend)(this)).ResetFaceDetailState();
			_controller = null;
			_characterAssetName = null;
			_isInitialized = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public void ApplyFaceDetailState(int faceDetailId, string assetKey, in StoryFlowFaceDetailParams faceDetailParams)
		{
			int num = 6;
			StoryFlowFacialExpressionFaceDetailBackend storyFlowFacialExpressionFaceDetailBackend5 = default;
			object obj2 = default;
			StoryFlowFacialExpressionFaceDetailBackend storyFlowFacialExpressionFaceDetailBackend2 = default;
			StoryFlowFacialExpressionFaceDetailBackend storyFlowFacialExpressionFaceDetailBackend4 = default;
			ActiveExpression activeExpression = default;
			StoryFlowFacialExpressionFaceDetailBackend storyFlowFacialExpressionFaceDetailBackend6 = default;
			int num3 = default;
			while (true)
			{
				StoryFlowFacialExpressionFaceDetailBackend storyFlowFacialExpressionFaceDetailBackend;
				int num2;
				StoryFlowFacialExpressionFaceDetailBackend storyFlowFacialExpressionFaceDetailBackend3;
				object obj;
				switch (num)
				{
				case 5:
					storyFlowFacialExpressionFaceDetailBackend5._currentAssetKey = (string)obj2;
					if (_activeExpression == null)
					{
						storyFlowFacialExpressionFaceDetailBackend2 = this;
						num = 1;
					}
					else
					{
						storyFlowFacialExpressionFaceDetailBackend2 = this;
						num = 0;
					}
					break;
				default:
					if (!_isInitialized)
					{
						return;
					}
					num = 13;
					break;
				case 1:
					storyFlowFacialExpressionFaceDetailBackend = storyFlowFacialExpressionFaceDetailBackend2;
					num2 = 0;
					goto IL_019f;
				case 8:
					storyFlowFacialExpressionFaceDetailBackend3 = storyFlowFacialExpressionFaceDetailBackend4;
					obj = null;
					goto IL_0178;
				case 4:
					((StoryFlowFacialExpressionFaceDetailBackend)(this)).ResetFaceDetailState();
					return;
				case 11:
				{
					_currentWeight = faceDetailParams.weight;
					ActiveExpression activeExpression2 = _activeExpression;
					if (activeExpression2 == null)
					{
						activeExpression = activeExpression2;
						num = 14;
					}
					else
					{
						activeExpression = activeExpression2;
						num = 9;
					}
					break;
				}
				case 10:
					storyFlowFacialExpressionFaceDetailBackend6._currentFaceDetailId = num3;
					goto IL_0142;
				case 13:
					num = (string.IsNullOrEmpty(assetKey) ? 4 : 3);
					break;
				case 3:
					if (!(_currentAssetKey != assetKey))
					{
						num = 7;
						break;
					}
					goto IL_0100;
				case 2:
					_activeExpression = ((ExpressionController)(_controller)).PlayExpression((string)(assetKey), (string)(_characterAssetName));
					if (_activeExpression == null)
					{
						storyFlowFacialExpressionFaceDetailBackend4 = this;
						num = 8;
					}
					else
					{
						storyFlowFacialExpressionFaceDetailBackend4 = this;
						num = 12;
					}
					break;
				case 12:
					storyFlowFacialExpressionFaceDetailBackend3 = storyFlowFacialExpressionFaceDetailBackend4;
					obj = assetKey;
					goto IL_0178;
				case 14:
					return;
				case 7:
					if (_activeExpression == null)
					{
						goto IL_0100;
					}
					goto IL_0142;
				case 0:
					storyFlowFacialExpressionFaceDetailBackend = storyFlowFacialExpressionFaceDetailBackend2;
					num2 = faceDetailId;
					goto IL_019f;
				case 9:
					{
						((ActiveExpression)(activeExpression)).SetWeight((_currentWeight));
						return;
					}
					IL_0178:
					obj2 = obj;
					storyFlowFacialExpressionFaceDetailBackend5 = storyFlowFacialExpressionFaceDetailBackend3;
					num = 5;
					break;
					IL_0100:
					num = 2;
					break;
					IL_019f:
					num3 = num2;
					storyFlowFacialExpressionFaceDetailBackend6 = storyFlowFacialExpressionFaceDetailBackend;
					num = 10;
					break;
					IL_0142:
					num = 11;
					break;
				}
			}
		}

		public void ResetFaceDetailState()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				default:
					if (_activeExpression != null)
					{
						num = 0;
						break;
					}
					goto IL_004d;
				case 0:
					num = ((UnityEngine.Object)(_controller) != (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 3:
					_activeExpression = null;
					goto IL_004d;
				case 2:
					((ActiveExpression)(_activeExpression)).CleanUp();
					goto IL_0055;
				case 1:
					((ExpressionController)(_controller)).StopExpression((ActiveExpression)(_activeExpression));
					goto IL_0055;
				case 4:
					{
						_currentAssetKey = null;
						_currentFaceDetailId = ExprUtility.Multiply((-1691519837), (0));
						_currentWeight = 1913848805;
						return;
					}
					IL_0055:
					num = 3;
					break;
					IL_004d:
					num = 4;
					break;
				}
			}
		}

		public void ExecuteManualUpdate()
		{
			int num = 0;
			ActiveExpression activeExpression = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((ActiveExpression)(activeExpression)).UpdateWeight();
					return;
				}
				ActiveExpression activeExpression2 = _activeExpression;
				if (activeExpression2 == null)
				{
					activeExpression = activeExpression2;
					num = 1;
				}
				else
				{
					activeExpression = activeExpression2;
					num = 2;
				}
			}
		}

		private string ResolveCharacterAssetName()
		{
			return StoryFlowSequencerConfigManager.GetCharacterAssetName((StoryFlowCharacterManager.GetRegisteredCharacterId((GameObject)(_actor))));
		}

		unsafe void IStoryFlowFaceDetailBackend.ApplyFaceDetailState(int faceDetailId, string assetKey, in StoryFlowFaceDetailParams faceDetailParams)
		{
			((StoryFlowFacialExpressionFaceDetailBackend)(this)).ApplyFaceDetailState((faceDetailId), (string)(assetKey), in *(StoryFlowFaceDetailParams*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref faceDetailParams)));
		}
	}
}
