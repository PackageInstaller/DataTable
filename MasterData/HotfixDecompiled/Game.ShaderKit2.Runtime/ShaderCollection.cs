public class ShaderCollection : MonoBehaviour
{
	[Serializable]
	public struct ShaderItem : IEquatable<ShaderItem>
	{
		[SerializeField]
		internal string name;

		[SerializeField]
		internal Shader shader;

		public bool Equals(ShaderItem other)
		{
			if (WrappersManagerImpl.IsPatched(10))
			{
				return WrappersManagerImpl.GetPatch(10).__Gen_Wrap_6(ref this, other);
			}
			if (shader == other.shader)
			{
				return string.Equals(name, other.name);
			}
			return false;
		}
	}

	private Dictionary<string, Shader> m_shaderLut;

	private static ShaderCollection s_ShaderCollection;

	[SerializeField]
	private ShaderItem[] m_shaders;

	[SerializeField]
	private ShaderVariantCollection[] m_shaderVariantCollections;

	public ShaderItem[] shaders
	{
		get
		{
			if (WrappersManagerImpl.IsPatched(0))
			{
				return WrappersManagerImpl.GetPatch(0).__Gen_Wrap_0(this);
			}
			return m_shaders;
		}
	}

	public ShaderVariantCollection[] shaderVariantCollections
	{
		get
		{
			if (WrappersManagerImpl.IsPatched(1))
			{
				return WrappersManagerImpl.GetPatch(1).__Gen_Wrap_1(this);
			}
			return m_shaderVariantCollections;
		}
	}

	public int totalCount
	{
		get
		{
			if (WrappersManagerImpl.IsPatched(8))
			{
				return WrappersManagerImpl.GetPatch(8).__Gen_Wrap_5(this);
			}
			if (m_shaders == null)
			{
				return 0;
			}
			return m_shaders.Length;
		}
	}

	public int loadedCount
	{
		get
		{
			if (WrappersManagerImpl.IsPatched(9))
			{
				return WrappersManagerImpl.GetPatch(9).__Gen_Wrap_5(this);
			}
			CheckInit();
			if (m_shaderLut == null)
			{
				return 0;
			}
			return m_shaderLut.Count;
		}
	}

	protected void Awake()
	{
		if (WrappersManagerImpl.IsPatched(2))
		{
			WrappersManagerImpl.GetPatch(2).__Gen_Wrap_2(this);
			return;
		}
		UnityEngine.Debug.Log("ShaderCollection.OnInitialize");
		if (s_ShaderCollection == null)
		{
			s_ShaderCollection = this;
		}
		CheckInit();
	}

	protected void OnDestroy()
	{
		if (WrappersManagerImpl.IsPatched(4))
		{
			WrappersManagerImpl.GetPatch(4).__Gen_Wrap_2(this);
			return;
		}
		UnityEngine.Debug.Log("ShaderCollection.OnUninitialize");
		m_shaderLut = null;
		m_shaders = null;
		if (s_ShaderCollection == this)
		{
			s_ShaderCollection = null;
		}
	}

	private void CheckInit()
	{
		if (WrappersManagerImpl.IsPatched(3))
		{
			WrappersManagerImpl.GetPatch(3).__Gen_Wrap_2(this);
		}
		else
		{
			if (m_shaderLut != null)
			{
				return;
			}
			UnityEngine.Debug.LogFormat("ShaderCollection Count: {0}", (m_shaders != null) ? m_shaders.Length : 0);
			m_shaderLut = new Dictionary<string, Shader>((m_shaders != null) ? m_shaders.Length : 0);
			if (m_shaders == null)
			{
				return;
			}
			try
			{
				for (int i = 0; i < m_shaders.Length; i++)
				{
					ShaderItem shaderItem = m_shaders[i];
					if ((bool)shaderItem.shader)
					{
						string text = shaderItem.shader.name;
						if (!m_shaderLut.ContainsKey(text))
						{
							m_shaderLut.Add(text, shaderItem.shader);
							continue;
						}
						UnityEngine.Debug.LogErrorFormat("Shader {0} already in cache.", text);
					}
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
		}
	}

	private Shader _Find(string name)
	{
		if (WrappersManagerImpl.IsPatched(5))
		{
			return WrappersManagerImpl.GetPatch(5).__Gen_Wrap_3(this, name);
		}
		CheckInit();
		Shader value = null;
		if (m_shaderLut != null)
		{
			m_shaderLut.TryGetValue(name, out value);
		}
		return value ?? Shader.Find(name);
	}

	public static Shader Find(string name)
	{
		if (WrappersManagerImpl.IsPatched(6))
		{
			return WrappersManagerImpl.GetPatch(6).__Gen_Wrap_4(name);
		}
		if ((bool)s_ShaderCollection)
		{
			return s_ShaderCollection._Find(name);
		}
		if (Application.isPlaying)
		{
			UnityEngine.Debug.LogWarning("You should initialize ShaderCollection before use it.");
		}
		return Shader.Find(name);
	}

	public void Dump()
	{
		if (WrappersManagerImpl.IsPatched(7))
		{
			WrappersManagerImpl.GetPatch(7).__Gen_Wrap_2(this);
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ShaderCollection dump:").AppendLine();
		stringBuilder.AppendFormat("Count: {0}", (m_shaders != null) ? m_shaders.Length : 0).AppendLine();
		if (m_shaders != null)
		{
			for (int i = 0; i < m_shaders.Length; i++)
			{
				ShaderItem shaderItem = m_shaders[i];
				stringBuilder.AppendFormat("[{0}]: {1}", i, shaderItem.name, shaderItem.shader ? "loaded." : "null").AppendLine();
			}
		}
		stringBuilder.Append("ShaderCollection end.").AppendLine();
		UnityEngine.Debug.Log(stringBuilder.ToString());
	}
}
