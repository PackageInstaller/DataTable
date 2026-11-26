using System.Collections.Generic;
using AzurEngine.Streamix.Archetype;
using AzurEngine.Streamix.Render;
using AzurEngine.Streamix.Utils;

namespace AzurEngine.Streamix.Core;

public class InstanceData : PoolClassBase<InstanceData>
{
	private InstanceProperty m_Properties;

	private List<DrawRenderInfo> m_DrawRenderInfos;

	public bool IsVisibleDirty;

	public bool IsVisibleInViewport;

	public bool IsVisibleInShadow;

	public int ArchetypeId { get; private set; }

	public int Index { get; private set; }

	public int ProxyIndex { get; private set; }

	public int EntryId { get; private set; }

	public int RequiredLod { get; private set; }

	public int CurrentLod { get; private set; }

	public string Name { get; private set; }

	public ShaderOverrideHandle ShaderOverride { get; private set; }

	public byte PassMask { get; private set; }

	public bool ShouldDraw { get; private set; }

	public bool MultiLods { get; private set; }

	public InstanceProperty PropertiesReadOnly => m_Properties;

	public Dictionary<string, bool> Keywords => m_Properties?.KeywordsReadOnly;

	public bool HasDrawRenderInfos
	{
		get
		{
			if (m_DrawRenderInfos != null)
			{
				return m_DrawRenderInfos.Count > 0;
			}
			return false;
		}
	}

	public List<DrawRenderInfo> DrawRenderInfosReadOnly => m_DrawRenderInfos;

	public bool IsAlive => ArchetypeId >= 0;

	internal InstanceProperty GetOrCreateProperties()
	{
		if (m_Properties == null)
		{
			m_Properties = new InstanceProperty();
		}
		return m_Properties;
	}

	internal List<DrawRenderInfo> GetOrCreateDrawRenderInfos()
	{
		if (m_DrawRenderInfos == null)
		{
			m_DrawRenderInfos = new List<DrawRenderInfo>();
		}
		return m_DrawRenderInfos;
	}

	public void Init(int index, int proxyIndex, int archetypeId, string name = null)
	{
		Index = index;
		ProxyIndex = proxyIndex;
		ArchetypeId = archetypeId;
		Name = name;
		PassMask = 0;
	}

	public void SetEntryId(int entryId)
	{
		EntryId = entryId;
	}

	public void SetCurrentLod(int currentLod)
	{
		CurrentLod = currentLod;
	}

	internal void SetShaderOverride(ShaderOverrideHandle setHandle)
	{
		ShaderOverride = setHandle;
	}

	public void SetRequiredLod(int requiredLod)
	{
		RequiredLod = requiredLod;
	}

	public void SetShouldDraw(bool shouldDraw)
	{
		ShouldDraw = shouldDraw;
	}

	public void SetMultiLods(bool multiLods)
	{
		MultiLods = multiLods;
	}

	public byte PassToBit(EShaderPassType pass)
	{
		return pass switch
		{
			EShaderPassType.Default => (byte)1, 
			EShaderPassType.GBuffer => (byte)2, 
			EShaderPassType.ShadowCaster => (byte)4, 
			_ => (byte)0, 
		};
	}

	public void AddPass(EShaderPassType passType)
	{
		PassMask |= PassToBit(passType);
	}

	public void RemovePass(EShaderPassType passType)
	{
		PassMask &= (byte)(~PassToBit(passType));
	}

	public bool HasPass(EShaderPassType passType)
	{
		return (PassMask & PassToBit(passType)) != 0;
	}

	public void SetVisible(EShaderPassType passType, bool visible)
	{
		switch (passType)
		{
		case EShaderPassType.Default:
		case EShaderPassType.GBuffer:
			IsVisibleInViewport = visible;
			break;
		case EShaderPassType.ShadowCaster:
			IsVisibleInShadow = visible;
			break;
		}
		IsVisibleDirty = true;
	}

	public void ClearPassMask()
	{
		PassMask = 0;
	}

	protected override void OnInit()
	{
		Index = -1;
		ProxyIndex = -1;
		ArchetypeId = -1;
		EntryId = -1;
		CurrentLod = -1;
		RequiredLod = -1;
		Name = null;
		ShaderOverride = ShaderOverrideHandle.Invalid;
		PassMask = 0;
		ShouldDraw = false;
		MultiLods = false;
		IsVisibleDirty = false;
		IsVisibleInViewport = false;
		IsVisibleInShadow = false;
	}

	protected override void OnRelease()
	{
		Name = null;
		m_DrawRenderInfos?.Clear();
		m_Properties?.Clear();
	}
}
