using Naninovel;
using UnityEngine;

public class QTENodeBase : MonoBehaviour
{
	public virtual void InitParam(int posX, int posY)
	{
		transform.localPosition = new Vector3(posX, posY, 0f);
	}

	public virtual void OnExit()
	{
	}

	protected void Exit()
	{
		CUQTEModeCustom uI = Engine.GetService<IUIManager>().GetUI<CUQTEModeCustom>();
		if (uI != null)
		{
			uI.Hide();
		}
	}
}
