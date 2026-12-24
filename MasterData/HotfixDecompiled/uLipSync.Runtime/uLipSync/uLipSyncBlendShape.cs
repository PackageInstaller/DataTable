namespace uLipSync
{
	[ExecuteAlways]
	public class uLipSyncBlendShape : AnimationBakableMonoBehaviour
	{
		[Serializable]
		public class BlendShapeInfo
		{
			public string blendShapeName;

			public string phoneme;

			public int index = -1;

			public float maxWeight = 1f;

			public float weight { get; set; }

			public float weightVelocity { get; set; }
		}

		public UpdateMethod updateMethod;

		public SkinnedMeshRenderer skinnedMeshRenderer;

		public List<BlendShapeInfo> blendShapes = new List<BlendShapeInfo>();

		public List<int> closeMouthBlendShapeIndices;

		public BlendShapeInfo mouthCloseblendShape = new BlendShapeInfo();

		public float maxBlendShapeValue = 100f;

		public float minVolume = -2.5f;

		public float maxVolume = -1f;

		[Range(1f, 10f)]
		public float volumeGain = 1f;

		[Range(0f, 0.3f)]
		public float smoothness = 0.05f;

		public bool usePhonemeBlend;

		[Tooltip("新角色：所有需要被口型/closeMouth 驱动的 SkinnedMeshRenderer")]
		public List<SkinnedMeshRenderer> blendShapeTargets = new List<SkinnedMeshRenderer>();

		[NonSerialized]
		public Func<bool> onApplyBlendShapesOverride;

		[NonSerialized]
		public Func<string, float, float, int> onUpdateMouthCloseOverride;

		private LipSyncInfo _info;

		private bool _lipSyncUpdated;

		private bool _lipSyncEventUpdated;

		private float _volume;

		private float _openCloseVelocity;

		private bool _suspended;

		private Coroutine _maxWeightBlendCoroutine;

		public bool UseStyleCloseMouth { get; set; } = true;

		public float currentVolume => volume;

		protected float volume => _volume;

		public event Action<int> OnCloseBsUpdate;

		public void InvokeCloseBsUpdate(int index)
		{
			OnCloseBsUpdate?.Invoke(index);
		}

		public void Suspend()
		{
			_suspended = true;
		}

		public void Resume()
		{
			_suspended = false;
		}

		public void ResetSession()
		{
			if (_maxWeightBlendCoroutine != null)
			{
				StopCoroutine(_maxWeightBlendCoroutine);
			}
			_maxWeightBlendCoroutine = null;
			_info = default;
			_lipSyncUpdated = (_lipSyncEventUpdated = false);
			_volume = (_openCloseVelocity = 0f);
			foreach (BlendShapeInfo blendShape in blendShapes)
			{
				float weight = (blendShape.weightVelocity = 0f);
				blendShape.weight = weight;
			}
			if (mouthCloseblendShape != null)
			{
				if (onApplyBlendShapesOverride == null && skinnedMeshRenderer != null && mouthCloseblendShape.index >= 0)
				{
					BlendShapeBridge.SetWeightByOriginalIndex(skinnedMeshRenderer, mouthCloseblendShape.index, 0f);
				}
				mouthCloseblendShape.phoneme = "MouthCloseDefault";
				mouthCloseblendShape.blendShapeName = null;
				mouthCloseblendShape.index = -1;
				mouthCloseblendShape.maxWeight = 0f;
			}
			UseStyleCloseMouth = true;
			ClearCloseActionListener();
		}

		private void UpdateLipSync()
		{
			UpdateVolume();
			UpdateVowels();
			_lipSyncUpdated = false;
		}

		public void OnLipSyncUpdate(LipSyncInfo info)
		{
			if (!_suspended)
			{
				_info = info;
				_lipSyncUpdated = true;
				_lipSyncEventUpdated = true;
				if (updateMethod == UpdateMethod.LipSyncUpdateEvent)
				{
					UpdateLipSync();
					OnApplyBlendShapes();
				}
			}
		}

		private void Update()
		{
			if (!_suspended)
			{
				if (updateMethod != UpdateMethod.LipSyncUpdateEvent)
				{
					UpdateLipSync();
				}
				if (updateMethod == UpdateMethod.Update)
				{
					OnApplyBlendShapes();
				}
			}
		}

		private void LateUpdate()
		{
			if (!_suspended)
			{
				if (updateMethod == UpdateMethod.LateUpdate)
				{
					OnApplyBlendShapes();
				}
				if (updateMethod == UpdateMethod.LipSyncSwitchLateUpdate && (_lipSyncEventUpdated || onApplyBlendShapesOverride != null))
				{
					OnApplyBlendShapes();
					_lipSyncEventUpdated = false;
				}
			}
		}

		private void FixedUpdate()
		{
			if (!_suspended && updateMethod == UpdateMethod.FixedUpdate)
			{
				OnApplyBlendShapes();
			}
		}

		private float SmoothDamp(float value, float target, ref float velocity)
		{
			return Mathf.SmoothDamp(value, target, ref velocity, smoothness);
		}

		private void UpdateVolume()
		{
			float target = 0f;
			if (_lipSyncUpdated && _info.rawVolume > 0f)
			{
				target = Mathf.Log10(_info.rawVolume * volumeGain);
				target = (target - minVolume) / Mathf.Max(maxVolume - minVolume, 0.0001f);
				target = Mathf.Clamp(target, 0f, 1f);
			}
			_volume = SmoothDamp(_volume, target, ref _openCloseVelocity);
		}

		private void UpdateVowels()
		{
			float num = 0f;
			Dictionary<string, float> phonemeRatios = _info.phonemeRatios;
			foreach (BlendShapeInfo blendShape in blendShapes)
			{
				float value = 0f;
				if (usePhonemeBlend)
				{
					if (phonemeRatios != null && !string.IsNullOrEmpty(blendShape.phoneme))
					{
						phonemeRatios.TryGetValue(blendShape.phoneme, out value);
					}
				}
				else
				{
					value = ((blendShape.phoneme == _info.phoneme) ? 1f : 0f);
				}
				float velocity = blendShape.weightVelocity;
				blendShape.weight = SmoothDamp(blendShape.weight, value, ref velocity);
				blendShape.weightVelocity = velocity;
				num += blendShape.weight;
			}
			foreach (BlendShapeInfo blendShape2 in blendShapes)
			{
				blendShape2.weight = ((num > 0f) ? (blendShape2.weight / num) : 0f);
			}
		}

		public void ApplyBlendShapes()
		{
			if (updateMethod == UpdateMethod.External)
			{
				OnApplyBlendShapes();
			}
		}

		public void ForceApplyBlendShapes()
		{
			OnApplyBlendShapes();
		}

		protected virtual void OnApplyBlendShapes()
		{
			if ((onApplyBlendShapesOverride != null && onApplyBlendShapesOverride()) || !skinnedMeshRenderer)
			{
				return;
			}
			foreach (BlendShapeInfo blendShape in blendShapes)
			{
				if (blendShape.index >= 0)
				{
					BlendShapeBridge.SetWeightByOriginalIndex(skinnedMeshRenderer, blendShape.index, 0f);
				}
			}
			foreach (BlendShapeInfo blendShape2 in blendShapes)
			{
				if (blendShape2.index >= 0)
				{
					float weightByOriginalIndex = BlendShapeBridge.GetWeightByOriginalIndex(skinnedMeshRenderer, blendShape2.index);
					weightByOriginalIndex += blendShape2.weight * blendShape2.maxWeight * volume * maxBlendShapeValue;
					BlendShapeBridge.SetWeightByOriginalIndex(skinnedMeshRenderer, blendShape2.index, weightByOriginalIndex);
				}
			}
			if (mouthCloseblendShape != null && mouthCloseblendShape.index >= 0)
			{
				float weight = CalculateCloseMouthWeight(volume) * mouthCloseblendShape.maxWeight * maxBlendShapeValue;
				BlendShapeBridge.SetWeightByOriginalIndex(skinnedMeshRenderer, mouthCloseblendShape.index, weight);
			}
		}

		public float CalculateCloseMouthWeight(float volumeIn, float threshold = 0.4f, float power = 2f)
		{
			if (volumeIn >= threshold)
			{
				return 0f;
			}
			return Mathf.Pow((threshold - volumeIn) / threshold, power);
		}

		public void ClearCloseActionListener()
		{
			OnCloseBsUpdate = null;
		}

		public BlendShapeInfo GetBlendShapeInfo(string phoneme)
		{
			foreach (BlendShapeInfo blendShape in blendShapes)
			{
				if (blendShape.phoneme == phoneme)
				{
					return blendShape;
				}
			}
			return null;
		}

		public int UpdateMouthCloseBlendShape(string blendShape, float bsMaxWeight, float blendInDuration)
		{
			if (mouthCloseblendShape == null)
			{
				mouthCloseblendShape = new BlendShapeInfo
				{
					phoneme = "MouthCloseDefault"
				};
			}
			if (onUpdateMouthCloseOverride != null)
			{
				return onUpdateMouthCloseOverride(blendShape, bsMaxWeight, blendInDuration);
			}
			if (closeMouthBlendShapeIndices == null)
			{
				return -1;
			}
			int originalIndexByName = BlendShapeBridge.GetOriginalIndexByName(skinnedMeshRenderer, blendShape);
			if (originalIndexByName >= 0 && closeMouthBlendShapeIndices.Contains(originalIndexByName))
			{
				float startWeight = (skinnedMeshRenderer ? (BlendShapeBridge.GetWeightByOriginalIndex(skinnedMeshRenderer, originalIndexByName) / maxBlendShapeValue) : 0f);
				mouthCloseblendShape.phoneme = "MouthClose_" + blendShape;
				mouthCloseblendShape.index = originalIndexByName;
				if (_maxWeightBlendCoroutine != null)
				{
					StopCoroutine(_maxWeightBlendCoroutine);
				}
				_maxWeightBlendCoroutine = StartCoroutine(BlendMaxWeightCoroutine(startWeight, bsMaxWeight, blendInDuration));
				return originalIndexByName;
			}
			mouthCloseblendShape.phoneme = "MouthCloseDefault";
			mouthCloseblendShape.index = -1;
			mouthCloseblendShape.maxWeight = 0f;
			OnCloseBsUpdate?.Invoke(-1);
			ClearCloseActionListener();
			return -1;
		}

		public void SetMouthCloseMaxWeight(float targetWeight, float duration)
		{
			if (_maxWeightBlendCoroutine != null)
			{
				StopCoroutine(_maxWeightBlendCoroutine);
			}
			_maxWeightBlendCoroutine = StartCoroutine(BlendMaxWeightCoroutine(mouthCloseblendShape.maxWeight, targetWeight, duration));
		}

		private IEnumerator BlendMaxWeightCoroutine(float startWeight, float targetWeight, float duration)
		{
			if (duration <= 0f)
			{
				mouthCloseblendShape.maxWeight = targetWeight;
				yield break;
			}
			float elapsed = 0f;
			while (elapsed < duration)
			{
				if (_suspended)
				{
					yield return null;
					continue;
				}
				elapsed += Time.deltaTime;
				mouthCloseblendShape.maxWeight = Mathf.Lerp(startWeight, targetWeight, elapsed / duration);
				yield return null;
			}
			mouthCloseblendShape.maxWeight = targetWeight;
		}

		public int UpdateLipsyncBlendShapes(string[] blendShapeNames, float[] bsMaxWeights)
		{
			if (blendShapeNames.Length != 5 || bsMaxWeights.Length != 5)
			{
				UnityEngine.Debug.LogWarning("[uLipSyncBlendShape] blendShapeNames and bsMaxWeights must both have length 5.");
				if (blendShapeNames.Length != 0)
				{
					UnityEngine.Debug.LogWarning("[uLipSyncBlendShape] blendShapeNames length: " + blendShapeNames.Length + ", values: " + string.Join(", ", blendShapeNames));
				}
				return -2;
			}
			if (!skinnedMeshRenderer)
			{
				UnityEngine.Debug.LogError("[uLipSyncBlendShape] SkinnedMeshRenderer is null");
				return -1;
			}
			ClearBlendShapes();
			string[] array = new string[5] { "A", "I", "U", "E", "O" };
			for (int i = 0; i < blendShapeNames.Length; i++)
			{
				AddBlendShape(array[i], blendShapeNames[i], bsMaxWeights[i]);
			}
			return 0;
		}

		public BlendShapeInfo AddBlendShape(string phoneme, string blendShape, float bsMaxWeight)
		{
			BlendShapeInfo blendShapeInfo = GetBlendShapeInfo(phoneme);
			if (blendShapeInfo == null)
			{
				blendShapeInfo = new BlendShapeInfo
				{
					phoneme = phoneme,
					maxWeight = bsMaxWeight,
					blendShapeName = blendShape
				};
			}
			blendShapes.Add(blendShapeInfo);
			if (!skinnedMeshRenderer)
			{
				UnityEngine.Debug.LogError("[uLipSyncBlendShape] SkinnedMeshRenderer is null");
				return blendShapeInfo;
			}
			blendShapeInfo.index = BlendShapeBridge.GetOriginalIndexByName(skinnedMeshRenderer, blendShape);
			return blendShapeInfo;
		}

		public void ClearBlendShapes()
		{
			blendShapes.Clear();
		}
	}
}
