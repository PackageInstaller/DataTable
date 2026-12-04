using System;
using System.Collections.Generic;

namespace CustomGamePlay;

[Serializable]
public class CompositeOrganChildConfig
{
	public EModuleCfgType ModuleType;

	public ECompositeOrganChildSpecialType SpecialType = ECompositeOrganChildSpecialType.Normal;

	public int ChildIndex;

	public bool SpawnWithOrgan = true;

	public bool DestroyWithOrgan = true;

	public ISingleSceneExportConfig SingleConfig;

	public int DpCtrlIndex;

	public List<int> DpIndexList;

	public float JumpDuration;

	public Seliz_float3 JumpScale;
}
