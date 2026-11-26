using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Gameplay.UI.Page.Common;

public class ModuleFrameTextureCSharp : UIModule
{
	protected const string TEXTURE_NAME = "textureName";

	protected const string COL = "col";

	protected const string ROW = "row";

	protected const string FRAME_COUNT = "frameCount";

	protected const string FPS = "fps";

	protected const string SET_COMPLETE = "setComplete";

	protected LFrameAnimImageBinderWrap<string> m_textureName;

	protected LFrameAnimImageBinderWrapInt m_col;

	protected LFrameAnimImageBinderWrapInt m_row;

	protected LFrameAnimImageBinderWrapInt m_frameCount;

	protected LFrameAnimImageBinderWrapFloat m_fps;

	protected LFrameAnimImageBinderWrapBool m_setComplete;

	private int m_frameId;

	private float m_lastFrameFps;

	public override void BindComponent()
	{
		base.BindComponent();
		m_textureName = new LFrameAnimImageBinderWrap<string>("textureName", bind);
		m_col = new LFrameAnimImageBinderWrapInt("col", bind);
		m_row = new LFrameAnimImageBinderWrapInt("row", bind);
		m_frameCount = new LFrameAnimImageBinderWrapInt("frameCount", bind);
		m_fps = new LFrameAnimImageBinderWrapFloat("fps", bind);
		m_setComplete = new LFrameAnimImageBinderWrapBool("setComplete", bind);
	}

	public override void Created()
	{
		m_frameId = 0;
		m_lastFrameFps = 0f;
	}

	public void SetFrameId(int frameId)
	{
		if (frameId <= 0)
		{
			Stop();
		}
		else if (m_frameId != frameId)
		{
			m_frameId = frameId;
			TDFrameTexture data = TDBaseTable<TDFrameTextureTable, TDFrameTexture, int>.GetData(m_frameId);
			if (data == null)
			{
				m_textureName.Value = "";
				return;
			}
			string path = ((data.frameImage.Length != 0) ? data.frameImage[0] : "");
			SetImage(path, data.column, data.row, data.frameNum, data.fps);
		}
	}

	public void SetImage(string path, int col, int row, int count, float fps)
	{
		if (!(m_textureName.Value == path))
		{
			m_textureName.Value = path;
			m_col.Value = ((col <= 0) ? 1 : col);
			m_row.Value = ((row <= 0) ? 1 : row);
			m_frameCount.Value = ((count > 0) ? count : (col * row));
			m_fps.Value = ((fps > 0f) ? fps : 8f);
			m_setComplete.Value = true;
		}
	}

	public void Stop()
	{
		if (m_fps.Value > 0f)
		{
			m_lastFrameFps = m_fps.Value;
			m_fps.Value = 0f;
		}
	}

	public void Play()
	{
		if (m_lastFrameFps > 0f)
		{
			m_fps.Value = m_lastFrameFps;
			m_lastFrameFps = 0f;
		}
	}
}
