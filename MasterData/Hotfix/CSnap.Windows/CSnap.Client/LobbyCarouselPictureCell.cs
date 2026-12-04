using CSnap.UIFramework;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class LobbyCarouselPictureCell : AUIItemView
{
	private MonoLobbyCarouselPictureCell _monoData;

	private ModelCarouselPicture _modelCarouselPicture;

	private int _id;

	private CarouselPictureInfo _data;

	private UIButton _btn;

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLobbyCarouselPictureCell>();
		}
		if (_modelCarouselPicture == null)
		{
			_modelCarouselPicture = ModelFacade4Lobby.GetModel<ModelCarouselPicture>();
		}
	}

	public void SetData(int id)
	{
		BindUI();
		_id = id;
		_data = _modelCarouselPicture.GetInfo(_id);
		if (_data.Id < 0)
		{
			UIUtils.SetActive(_monoData.rawimgPic.gameObject, flag: true);
			UIUtils.SetImageAsync(_data.Image, _monoData.rawimgPic);
			return;
		}
		int cacheId = _id;
		_modelCarouselPicture.GetTextureByUrl(_data.Image, (bool result, Texture2D tex) =>
		{
			if (_data != null && _data.Id == cacheId && !(_monoData == null) && !(_monoData.rawimgPic.gameObject == null))
			{
				UIUtils.SetActive(_monoData.rawimgPic.gameObject, result);
				if (result)
				{
					_monoData.rawimgPic.texture = tex;
				}
			}
		});
	}
}
