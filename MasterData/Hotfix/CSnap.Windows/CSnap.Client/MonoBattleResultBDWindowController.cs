using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultBDWindowController : UIMonoBase
{
	public Transform contentvictory;

	public Transform contentdraw;

	public Transform contentdefeated;

	public Toggle toggleaddfriend;

	public Toggle togglereport;

	public UITextMeshPro txtmapname;

	public UITextMeshPro txtplayername;

	public Button btncontinue;

	public Image imgbg;

	public UITextMeshPro txtenter;

	public Image imgiconbg;

	public Image imgicon;

	public Button btnshare;

	public Transform contentmain;

	public Transform templaterole;

	public Image imgbg2;

	public RawImage rawimgrole;

	public UITextMeshPro txtkda;

	public Image imgscore;

	public Image imgmvp;

	public UITextMeshPro txtscore;

	public Button btnreport;

	public Image imgreport;

	public Button btnaddfriend;

	public Image imgaddfriend;

	public Transform contentdata;

	public UITextMeshPro txtdatatitle;

	public UITextMeshPro txtdatanumber;

	public Slider sliderdata;

	public Transform contentcard;

	public Transform content;

	public Image imgcardicon;

	public Image imgqualitylight;

	public Transform maskquality;

	public Image imgquality;

	public Image imglockbg;

	public UITextMeshPro txtlock;

	public Image imglight;

	public override void RegisterUI()
	{
		base.RegisterUI();
		contentvictory = GetUIObjectByIndex<Transform>(0);
		contentdraw = GetUIObjectByIndex<Transform>(1);
		contentdefeated = GetUIObjectByIndex<Transform>(2);
		toggleaddfriend = GetUIObjectByIndex<Toggle>(3);
		togglereport = GetUIObjectByIndex<Toggle>(4);
		txtmapname = GetUIObjectByIndex<UITextMeshPro>(5);
		txtplayername = GetUIObjectByIndex<UITextMeshPro>(6);
		btncontinue = GetUIObjectByIndex<Button>(7);
		imgbg = GetUIObjectByIndex<Image>(8);
		txtenter = GetUIObjectByIndex<UITextMeshPro>(9);
		imgiconbg = GetUIObjectByIndex<Image>(10);
		imgicon = GetUIObjectByIndex<Image>(11);
		btnshare = GetUIObjectByIndex<Button>(12);
		contentmain = GetUIObjectByIndex<Transform>(13);
		templaterole = GetUIObjectByIndex<Transform>(14);
		imgbg2 = GetUIObjectByIndex<Image>(15);
		rawimgrole = GetUIObjectByIndex<RawImage>(16);
		txtkda = GetUIObjectByIndex<UITextMeshPro>(17);
		imgscore = GetUIObjectByIndex<Image>(18);
		imgmvp = GetUIObjectByIndex<Image>(19);
		txtscore = GetUIObjectByIndex<UITextMeshPro>(20);
		btnreport = GetUIObjectByIndex<Button>(21);
		imgreport = GetUIObjectByIndex<Image>(22);
		btnaddfriend = GetUIObjectByIndex<Button>(23);
		imgaddfriend = GetUIObjectByIndex<Image>(24);
		contentdata = GetUIObjectByIndex<Transform>(25);
		txtdatatitle = GetUIObjectByIndex<UITextMeshPro>(26);
		txtdatanumber = GetUIObjectByIndex<UITextMeshPro>(27);
		sliderdata = GetUIObjectByIndex<Slider>(28);
		contentcard = GetUIObjectByIndex<Transform>(29);
		content = GetUIObjectByIndex<Transform>(30);
		imgcardicon = GetUIObjectByIndex<Image>(31);
		imgqualitylight = GetUIObjectByIndex<Image>(32);
		maskquality = GetUIObjectByIndex<Transform>(33);
		imgquality = GetUIObjectByIndex<Image>(34);
		imglockbg = GetUIObjectByIndex<Image>(35);
		txtlock = GetUIObjectByIndex<UITextMeshPro>(36);
		imglight = GetUIObjectByIndex<Image>(37);
	}
}
