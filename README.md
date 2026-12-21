# World Lyrics

A VRChat avatar effect that puts the song you are listening to into the world.

Each lyric line lands a few metres in front of where you are looking, stays fixed in the world, and fades away a few lines later — so the song trails behind you as you walk. Up to three lines stay at once, every line in its own spot (they never stack), with a small random offset. Letters you walk into fly apart. Translated songs show the translation under the newest line.

- Soft blurred write-in / write-out per letter
- Lines never stack: four lanes left/right, never above eye height + 0.3 m
- Body contacts: only the letters you (or anyone) bump into scatter
- Always drawn in front: walls and stairs never swallow letters; behind a wall they turn faint and frosted
- Lighting slider: from a soft glow tinted by the world's colour to fully lit by the world's light probes and main light
- 13,000+ glyphs: Simplified / Traditional Chinese, Japanese kana + kanji, Latin, symbols

## Requirements

- Unity 2022.3 with VRChat SDK - Avatars 3.7 or newer (VRC Constraints, Contacts)
- [Modular Avatar](https://modular-avatar.nadena.dev/) 1.9 or newer
- A humanoid avatar

## Install

1. Import `WorldLyrics.unitypackage`.
2. Select your avatar in the hierarchy.
3. **Tools → World Lyrics → Add to Selected Avatar**.
4. Upload.

Everything is added non-destructively under a `World Lyrics` object on the avatar (Modular Avatar merges the animator, parameters and menu at build time). Generated assets go to `Assets/WorldLyrics/Generated/<avatar>`. **Tools → World Lyrics → Remove from Selected Avatar** removes both.

## Menu (World Lyrics)

| Control | Parameter | |
|---|---|---|
| 世界歌词 Lyrics | `LyrWorld` | on / off |
| 墙后变淡 Frost | `LyrWall` | turns on a tiny depth light so every world gets the frosted look behind walls (≈0.6 ms) |
| 光影融合 Lighting | `LyrLit` | 0 = glow, 1 = lit by the world |

## Cost

- 98 synced parameter bits (88 for the text stream)
- 12 contact receivers, 4 VRC Parent Constraints + 2 constraints on a follow point
- 1 skinned mesh, 1 material, about 1,600 vertices
- Two 4096² BC4 glyph atlases (≈21 MB VRAM)

## Sending lyrics (OSC, protocol v4)

The avatar is driven by an OSC sender on your PC (for example [vrc-lyrics](https://github.com/Naven-reborn) by 1dce). Glyph indices come from `Font/charmap.json` (`chars[i]` is glyph `i`, glyph 0 is the space).

Synced Int parameters: `LyrPtr`, `LyrH0..LyrH4`, `LyrL0..LyrL4`. Set the value parameters first, then `LyrPtr`; hold every packet for one sync tick (≈150 ms) and never send the same `LyrPtr` twice in a row (send 0 in between).

| `LyrPtr` | Meaning |
|---|---|
| 1..10 | back buffer X, glyphs `5·(ptr−1)+j` = `LyrHj·256 + LyrLj` (j = 0..4, max 48 glyphs) |
| 11..20 | back buffer Y (translation), glyphs `5·(ptr−11)+j` |
| 100 / 101 | length of X / Y = `LyrL0` |
| 110 | ROLL (songs without translation): previous ← current, current ← next, next ← X |
| 111 | TRANS: current ← X (the original) |
| 113 | TRANS: translation ← Y (may arrive after 111) |
| 112 | hide everything |

Commands latch X / Y immediately, so the next line can be written right after a command. A command starts a 1.2 s write-out of the old text, so send it 1.2 s before the line starts. In ROLL mode the line in "next" becomes the world line on the following ROLL (prime with one ROLL before the first line). `LyrH0` on a command is an optional speed-up (1 + H0/32); send 0.

## Tuning

Placement, size, lanes, randomness, hit radius and look are material properties on `Generated/<avatar>/World Lyrics.mat`.

## Notes

- Positions come from where your head was when each line landed, so every viewer sees them in the same place.
- "Behind a wall" needs a depth texture: worlds with realtime shadows have one; otherwise turn on Frost (or the letters simply stay whole).

## License

World Lyrics © 2026 1dce, licensed under [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/) — no commercial use; credit 1dce; share changes under the same license. See `LICENSE.md` and `THIRD_PARTY_NOTICES.md` (glyph atlas fonts).

---

# World Lyrics（世界歌词）

VRChat 模型特效：你正在听的歌，歌词会落在你眼前的世界里。

每句歌词出现在你视线前方几米、固定在世界中，几句之后淡出——走起来歌词就一路留在身后。同时最多留三句，每句有自己的位置（不会叠在一起）并带一点随机偏移。被身体撞到的字会四散飞开。有翻译的歌，翻译显示在最新那句下面。

- 逐字模糊出现 / 模糊消失
- 不重叠：四条车道左右交替，最高不超过眼睛上方 0.3 米
- 身体接触：只有被撞到（自己或别人）的那几个字会飞散
- 永远显示在最前面：墙和楼梯不会吞字；在墙后会变淡、变模糊（磨砂玻璃效果）
- 光影融合滑条：从带世界色调的柔光，到完全被世界的光照探针和主光照亮
- 13000+ 字形：简繁中文、日文假名和汉字、拉丁字母、符号

## 需要

- Unity 2022.3 + VRChat SDK Avatars 3.7 及以上
- [Modular Avatar](https://modular-avatar.nadena.dev/) 1.9 及以上
- 人形模型

## 安装

1. 导入 `WorldLyrics.unitypackage`。
2. 在层级里选中你的模型。
3. **Tools → World Lyrics → Add to Selected Avatar**。
4. 上传。

所有东西都以非破坏方式加在模型下的 `World Lyrics` 物体上（构建时由 Modular Avatar 合并动画器、参数和菜单），生成的资源在 `Assets/WorldLyrics/Generated/<模型名>`。**Tools → World Lyrics → Remove from Selected Avatar** 可以一并移除。

## 菜单

- **世界歌词**：开关
- **墙后变淡**：点亮一盏极小的深度灯，让所有世界都有墙后磨砂效果（约 0.6 ms）
- **光影融合**：0 = 发光，1 = 被世界照亮

## 开销

同步参数 98 位；12 个接触；1 个蒙皮网格、1 个材质、约 1600 顶点；两张 4096² BC4 字库（约 21 MB 显存）。

## 发送歌词

由电脑上的 OSC 发送端驱动（例如作者的歌词软件），协议见上方英文「Sending lyrics」一节，字形编号来自 `Font/charmap.json`。

## 许可

World Lyrics © 2026 1dce，采用 [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.zh-hans)：禁止商用、需署名、修改后以相同许可发布。字库字体来源见 `THIRD_PARTY_NOTICES.md`。
