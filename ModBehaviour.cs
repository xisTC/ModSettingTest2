using System;
using System.Collections.Generic;
using Duckov.Modding;
using ModSettingTest1;
using UnityEngine;
using ModSetting.Api;

namespace ModSettingTest2 {
    public class ModBehaviour: Duckov.Modding.ModBehaviour {
        private SettingsBuilder settingsBuilder;
        

        private void OnDisable() {
            Setting.Clear();
        }
        private void AddUI() {
            settingsBuilder
                .AddDropdownList("D1", "下拉列表1", new List<string> { "选项1", "选项2", "选项3" }, Setting.Dropdown1, Setting.SetDropdown1)
                .AddDropdownList("D2", "下拉列表2", new List<string> { "选项7", "选项8", "选项9" }, Setting.Dropdown2, Setting.SetDropdown2)
                .AddToggle("T1", "按钮1", Setting.Toggle1, Setting.SetToggle1)
                .AddToggle("T2", "按钮2", Setting.Toggle2, Setting.SetToggle2)
                .AddSlider("S1", "滑块1", Setting.Slider1, new Vector2(0, 100), Setting.SetSlider1)
                .AddSlider("S2", "滑块2", Setting.Slider2, new Vector2(0, 1000), Setting.SetSlider2, 2)
                .AddSlider("S3", "滑块3", 60, new Vector2(0, 1000), null, 3, 8)
                .AddSlider("S4", "滑块4", 50, 0, 200, value => { Debug.Log("滑块4:" + value); })
                .AddInput("I1", "输入框1", Setting.Input1, 40, Setting.SetInput1)
                .AddInput("I2", "输入框2", Setting.Input2, 50, Setting.SetInput2)
                .AddKeybinding("K1", "按键绑定1", Setting.Keybinding1, KeyCode.Alpha1,Setting.SetKeybinding1)
                .AddKeybinding("K2", "按键绑定2", Setting.Keybinding2, KeyCode.Alpha0, Setting.SetKeybinding2)
                .AddButton("T3", "点击移除S2","移除" ,() => {
                    settingsBuilder.RemoveUI("S2", result => { Debug.Log($"移除{(result ? "成功" : "失败")}"); });
                });
        }
        //因为引用dll，必须先启用ModSetting，所以下面这个函数添加UI就够了
        protected override void OnAfterSetup() {
            //此mod，Setup后,尝试进行初始化
            //先从ModSetting中读取配置
            settingsBuilder = SettingsBuilder.Create(info);
            Setting.Init(settingsBuilder);
            AddUI();
        }
    }
}