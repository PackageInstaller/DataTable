using UnityEngine;

[ExecuteInEditMode]
public class TerrainAuxiliaryComp : MonoBehaviour
{
	[Header("地形高度混合参数（所有 TerrainAuxiliaryComp 实例共享）")]
	[Tooltip("高度对比度 _HeightContrast：mask.b 的高度对比度，越大层间边界越锐利。修改后请点击 Apply 同步。")]
	[SerializeField]
	[Range(0f, 10f)]
	private float heightContrast = 1.5f;

	[Tooltip("高度基准偏置 _HeightBase：>0 时让所有层都更突出。修改后请点击 Apply 同步。")]
	[SerializeField]
	[Range(-1f, 1f)]
	private float heightBase;

	[Tooltip("权重缩放 _WeightScale：控制 weightmap 对混合结果的影响强度。修改后请点击 Apply 同步。")]
	[SerializeField]
	[Range(1f, 4f)]
	private float weightScale = 1f;

	private static float s_HeightContrast = 1.5f;

	private static float s_HeightBase = 0f;

	private static float s_WeightScale = 1f;

	private static bool s_Initialized = false;

	public float HeightContrast => heightContrast;

	public float HeightBase => heightBase;

	public float WeightScale => weightScale;

	private void OnValidate()
	{
		s_HeightContrast = heightContrast;
		s_HeightBase = heightBase;
		s_WeightScale = weightScale;
		s_Initialized = true;
	}

	public void ApplyToAll()
	{
		s_HeightContrast = heightContrast;
		s_HeightBase = heightBase;
		s_WeightScale = weightScale;
		s_Initialized = true;
	}

	private void Update()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}
}
