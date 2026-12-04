using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Extension;

[ExecuteAlways]
public abstract class OperableData : MonoBehaviour
{
	public abstract Operable.OperableDataType TYPE { get; }

	public virtual Vector4 ParamsVector { get; }

	public virtual Color ParamsColor { get; }

	public virtual float ParamsFloat { get; }

	private void OnEnable()
	{
		Operable.Instance.AddOperableData(this);
	}

	private void OnDisable()
	{
		Operable.Instance.RemoveOperableData(this);
	}

	public virtual void ExecuteSelf(CommandBuffer cmd)
	{
	}
}
