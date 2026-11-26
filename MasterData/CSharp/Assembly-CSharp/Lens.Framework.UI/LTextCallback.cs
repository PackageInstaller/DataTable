using System;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LTextCallback : BaseMeshEffect
{
	public Action modifyCallback;

	private Text m_text;

	protected override void Awake()
	{
		m_text = GetComponent<Text>();
	}

	public override void ModifyMesh(VertexHelper vh)
	{
		if (modifyCallback != null)
		{
			modifyCallback();
		}
	}
}
