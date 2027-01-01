open ASDFcalc.Cli
open ASDFcalc.Domain
open System
open System.Threading

let rec mainLoop () =
    printf "> "

    match Console.ReadLine() with
    | null ->
        printfn "오류가 발생해 프로그램을 종료합니다."
        0
    | line ->

        match parseCommand line with
        | Some Quit ->
            execute Quit
            Thread.Sleep(500)
            0
        | Some cmd ->
            execute cmd
            mainLoop ()
        | _ ->
            printfn "명령어를 다시 확인해주세요. help를 눌러 도움말을 출력하세요."
            mainLoop ()

[<EntryPoint>]
let main _argv =
    printfn "ASDFcalc에 오신 것을 환영합니다. help를 눌러 도움말을 출력하세요."
    mainLoop ()
