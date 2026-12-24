[ExecuteAlways]
public class PerObjectShadowLight : MonoBehaviour
{
	public bool IsPrimary { get; set; }

	private void OnEnable()
	{
		((PerObjectShadowMgr)(PerObjectShadowMgr.Instance)).AddPerObjectShadowLight((PerObjectShadowLight)(this));
	}

	private void OnDisable()
	{
		((PerObjectShadowMgr)(PerObjectShadowMgr.Instance)).RemovePerObjectShadowLight((PerObjectShadowLight)(this));
	}
}
