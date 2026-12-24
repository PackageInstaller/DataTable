namespace VGame.ModelView
{
	public interface IUIDOTween
	{
		void InitAnim();

		void ResetAnim();

		System.Threading.Tasks.Task OnShow();

		System.Threading.Tasks.Task OnHide();
	}
}
