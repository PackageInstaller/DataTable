namespace VGame.UniScript.Impl
{
	public class CLIP_CameraMoveHandler : AActionClipHandler<CLIP_CameraMove>
	{
		public override void OnEnter(CLIP_CameraMove clip)
		{
			((CLIP_CameraMove)(clip)).UpdateTransform();
			TraceRt.ViewEnter((358854978));
			((AActionClipHandler<CLIP_CameraMove>)(this)).OnEnter((CLIP_CameraMove)(clip));
			TraceRt.ViewExit();
		}
	}
}
