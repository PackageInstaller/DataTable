namespace uLipSync
{
	public class uLipSyncTexture : MonoBehaviour
	{
		[Serializable]
		public class TextureInfo
		{
			public string phoneme;

			public Texture texture;

			public Vector2 uvScale = Vector2.one;

			public Vector2 uvOffset = Vector2.zero;
		}

		public UpdateMethod updateMethod;

		public Renderer targetRenderer;

		public List<TextureInfo> textures = new List<TextureInfo>();

		public float minVolume = -2.5f;

		[Range(0f, 1f)]
		public float minDuration = 0.1f;

		private Material _mat;

		private Texture _initialTexture;

		private LipSyncInfo _info;

		private List<string> _phonemeHistory = new List<string>();

		private Dictionary<string, int> _phonemeCountTable = new Dictionary<string, int>();

		private float _keepTimer;

		private bool _lipSyncUpdated;

		private float _volume = -100f;

		private string _phoneme = "";

		public Texture initialTexture
		{
			get
			{
				if ((bool)_initialTexture)
				{
					return _initialTexture;
				}
				if ((bool)targetRenderer && (bool)targetRenderer.sharedMaterial)
				{
					return targetRenderer.sharedMaterial.mainTexture;
				}
				return Texture2D.whiteTexture;
			}
			private set
			{
				_initialTexture = value;
			}
		}

		public void OnLipSyncUpdate(LipSyncInfo info)
		{
			_info = info;
			_lipSyncUpdated = true;
			if (updateMethod == UpdateMethod.LipSyncUpdateEvent)
			{
				UpdateLipSync();
				Apply();
			}
		}

		private void Update()
		{
			if (updateMethod != UpdateMethod.LipSyncUpdateEvent)
			{
				UpdateLipSync();
			}
			if (updateMethod == UpdateMethod.Update)
			{
				Apply();
			}
		}

		private void LateUpdate()
		{
			if (updateMethod == UpdateMethod.LateUpdate)
			{
				Apply();
			}
		}

		private void FixedUpdate()
		{
			if (updateMethod == UpdateMethod.FixedUpdate)
			{
				Apply();
			}
		}

		private void UpdateLipSync()
		{
			UpdateVolume();
			UpdateVowels();
			_lipSyncUpdated = false;
		}

		private void UpdateVolume()
		{
			_volume = 0f;
			if (_lipSyncUpdated && _info.rawVolume > 0f)
			{
				_volume = Mathf.Log10(_info.rawVolume);
			}
		}

		private void UpdateVowels()
		{
			if (_lipSyncUpdated && _volume > minVolume)
			{
				_phonemeHistory.Add(_info.phoneme);
			}
			else
			{
				_phonemeHistory.Add("");
			}
			int num = (int)Mathf.Max(minDuration / Time.deltaTime, 1f);
			while (_phonemeHistory.Count > num)
			{
				_phonemeHistory.RemoveAt(0);
			}
			_phonemeCountTable.Clear();
			foreach (string item in _phonemeHistory)
			{
				if (_phonemeCountTable.ContainsKey(item))
				{
					Dictionary<string, int> phonemeCountTable = _phonemeCountTable;
					string key = item;
					int value = phonemeCountTable[key] + 1;
					phonemeCountTable[key] = value;
				}
				else
				{
					_phonemeCountTable.Add(item, 0);
				}
			}
			_keepTimer += Time.deltaTime;
			if (_keepTimer < minDuration)
			{
				return;
			}
			int num2 = 0;
			string text = "";
			foreach (KeyValuePair<string, int> item2 in _phonemeCountTable)
			{
				if (item2.Value > num2)
				{
					text = item2.Key;
					num2 = item2.Value;
				}
			}
			if (_phoneme != text)
			{
				_keepTimer = 0f;
				_phoneme = text;
			}
		}

		private void Apply()
		{
			if (!targetRenderer)
			{
				return;
			}
			if (!_mat)
			{
				_initialTexture = targetRenderer.sharedMaterial.mainTexture;
				_mat = targetRenderer.material;
			}
			foreach (TextureInfo texture2 in textures)
			{
				if (!(_phoneme != texture2.phoneme))
				{
					Texture texture = texture2.texture ?? _initialTexture;
					if ((bool)texture && texture != _mat.mainTexture)
					{
						_mat.mainTexture = texture;
					}
					_mat.mainTextureScale = texture2.uvScale;
					_mat.mainTextureOffset = texture2.uvOffset;
				}
			}
		}
	}
}
